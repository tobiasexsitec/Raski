using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

/// <summary>
/// The global register is small (a few hundred rows), so the whole collection is
/// cached in memory and filtered locally. That gives instant autocomplete and zero
/// reads per keystroke. The cache is invalidated on every write.
/// </summary>
public sealed class IngredientService(FirebaseInterop interop) : IIngredientService
{
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private List<Ingredient>? _ingredients;
    private List<UnitDefinition>? _units;
    private List<string>? _tags;

    public event Action? Changed;

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);
        return _ingredients!;
    }

    public async Task<IReadOnlyList<string>> GetTagsAsync(CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);
        return _tags!;
    }

    public async Task<string> AddTagAsync(string tag, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);

        var normalized = IngredientFilter.Normalize(tag.Trim());

        if (normalized.Length == 0)
        {
            throw new ArgumentException("Taggen saknar namn.", nameof(tag));
        }

        if (_tags!.Contains(normalized))
        {
            return normalized;
        }

        // The document id is the normalized name, which makes the write idempotent.
        await interop.SetDocumentAsync($"tags/{normalized}", new
        {
            name = normalized,
            nameLower = normalized
        }, ct: ct);

        _tags!.Add(normalized);
        Changed?.Invoke();

        return normalized;
    }

    public async Task DeleteTagAsync(string tag, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);

        var normalized = IngredientFilter.Normalize(tag);

        if (IngredientTags.All.Contains(normalized))
        {
            throw new ArgumentException("De inbyggda taggarna kan inte tas bort.", nameof(tag));
        }

        // Ingredients first, so a failure leaves the tag in the register where the removal can be retried.
        foreach (var ingredient in _ingredients!.Where(i => i.Tags.Any(t => IngredientFilter.Normalize(t) == normalized)).ToList())
        {
            await interop.UpdateDocumentAsync($"ingredients/{ingredient.Id}", new
            {
                tags = ingredient.Tags.Where(t => IngredientFilter.Normalize(t) != normalized).ToArray()
            }, ct);
        }

        var documents = await interop.QueryAsync<TagDocument>("tags", new FirestoreQuery(), ct);

        foreach (var document in documents.Where(d => IngredientFilter.Normalize(d.NameLower ?? d.Name ?? d.Id) == normalized))
        {
            await interop.DeleteDocumentAsync($"tags/{document.Id}", ct);
        }

        Invalidate();
    }

    public async Task<IReadOnlyList<Ingredient>> SearchAsync(string prefix, int limit = 8, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);
        return IngredientFilter.Search(_ingredients!, prefix, limit);
    }

    public async Task<IReadOnlyList<string>> SearchUnitsAsync(string prefix, int limit = 8, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);
        return IngredientFilter.SearchUnits(_units!.Select(u => u.Name), prefix, limit);
    }

    public async Task<IReadOnlyList<UnitDefinition>> GetUnitsAsync(CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);
        return _units!;
    }

    public async Task UpdateUnitAsync(UnitDefinition unit, CancellationToken ct = default)
    {
        var name = UnitDefinition.Normalize(unit.Name);

        if (name.Length == 0)
        {
            throw new ArgumentException("Enheten saknar namn.", nameof(unit));
        }

        await interop.UpdateDocumentAsync($"units/{unit.Id}", new
        {
            name,
            nameLower = name,
            plural = UnitDefinition.Normalize(unit.Plural)
        }, ct);

        Invalidate();
    }

    public async Task<int> NormalizeUnitsAsync(CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);

        var changes = 0;

        foreach (var group in _units!.GroupBy(u => UnitDefinition.Normalize(u.Name)))
        {
            var units = group.ToList();
            var keeper = units.FirstOrDefault(u => u.Id == group.Key) ?? units[0];
            var plural = units
                .Select(u => UnitDefinition.Normalize(u.Plural))
                .FirstOrDefault(p => p.Length > 0) ?? "";

            if (keeper.Name != group.Key || (keeper.Plural ?? "") != plural)
            {
                await interop.UpdateDocumentAsync($"units/{keeper.Id}", new
                {
                    name = group.Key,
                    nameLower = group.Key,
                    plural
                }, ct);
                changes++;
            }

            // Units are referenced by name, not id, so duplicates can simply be removed.
            foreach (var duplicate in units.Where(u => u != keeper))
            {
                await interop.DeleteDocumentAsync($"units/{duplicate.Id}", ct);
                changes++;
            }
        }

        // The cached models are already normalized on read, so compare against the raw documents.
        var ingredients = await interop.QueryAsync<IngredientDocument>("ingredients", new FirestoreQuery(), ct);

        foreach (var ingredient in ingredients)
        {
            var raw = ingredient.DefaultUnit ?? "";
            var normalized = UnitDefinition.Normalize(raw);

            if (raw == normalized)
            {
                continue;
            }

            await interop.UpdateDocumentAsync($"ingredients/{ingredient.Id}", new
            {
                defaultUnit = normalized
            }, ct);
            changes++;
        }

        Invalidate();
        return changes;
    }

    public string FormatUnit(string? unit, decimal amount)
    {
        var trimmed = unit?.Trim() ?? "";

        if (trimmed.Length == 0 || _units is null)
        {
            return trimmed;
        }

        return _units.FirstOrDefault(u => u.Matches(trimmed))?.For(amount) ?? trimmed;
    }

    public string FormatUnit(string? unit, string? quantity) =>
        decimal.TryParse(
            (quantity ?? "").Trim().Replace(',', '.'),
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture,
            out var amount)
            ? FormatUnit(unit, amount)
            : unit?.Trim() ?? "";

    public Task<Ingredient> GetOrCreateAsync(string name, string? unit, CancellationToken ct = default) =>
        GetOrCreateAsync(name, unit, [], ct);

    public async Task<Ingredient> GetOrCreateAsync(string name, string? unit, IReadOnlyList<string> defaultTags, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);

        var normalizedUnit = UnitDefinition.Normalize(unit);
        var trimmed = Capitalize(name.Trim());
        var nameLower = IngredientFilter.Normalize(trimmed);

        if (nameLower.Length == 0)
        {
            throw new ArgumentException("Ingrediensen saknar namn.", nameof(name));
        }

        var existing = _ingredients!.FirstOrDefault(i => i.NameLower == nameLower);

        if (existing is not null)
        {
            var resolvedId = await ResolveIdAsync(existing.Id, ct);
            return _ingredients!.First(i => i.Id == resolvedId);
        }

        var id = await interop.AddDocumentAsync("ingredients", new
        {
            name = trimmed,
            nameLower,
            tags = defaultTags.ToArray(),
            defaultUnit = normalizedUnit,
            createdAt = FirestoreFormat.UtcNow()
        }, ct);

        var created = new Ingredient
        {
            Id = id,
            Name = trimmed,
            NameLower = nameLower,
            Tags = [.. defaultTags],
            DefaultUnit = normalizedUnit.Length > 0 ? normalizedUnit : null
        };

        _ingredients!.Add(created);
        await EnsureUnitAsync(normalizedUnit, ct);
        Changed?.Invoke();

        return created;
    }

    public async Task UpdateAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        var trimmed = Capitalize(ingredient.Name.Trim());
        var defaultUnit = UnitDefinition.Normalize(ingredient.DefaultUnit);

        await interop.UpdateDocumentAsync($"ingredients/{ingredient.Id}", new
        {
            name = trimmed,
            nameLower = IngredientFilter.Normalize(trimmed),
            tags = ingredient.Tags.ToArray(),
            defaultUnit
        }, ct);

        await EnsureUnitAsync(defaultUnit, ct);
        Invalidate();
    }

    /// Uppercases the first letter so names are stored consistently.
    private static string Capitalize(string value) =>
        value.Length == 0 ? value : char.ToUpperInvariant(value[0]) + value[1..];

    public async Task DeleteAsync(string ingredientId, CancellationToken ct = default)
    {
        await interop.DeleteDocumentAsync($"ingredients/{ingredientId}", ct);
        Invalidate();
    }

    public async Task MergeAsync(string sourceId, string targetId, CancellationToken ct = default)
    {
        if (sourceId == targetId)
        {
            return;
        }

        // Flag the duplicate instead of deleting it so existing meal documents,
        // which embed the ingredient id, can still be resolved.
        await interop.UpdateDocumentAsync($"ingredients/{sourceId}", new
        {
            mergedIntoId = targetId
        }, ct);

        Invalidate();
    }

    public async Task<string> ResolveIdAsync(string ingredientId, CancellationToken ct = default)
    {
        await EnsureLoadedAsync(ct);

        var currentId = ingredientId;

        // Guarded against cycles and long chains created by repeated merges.
        for (var hops = 0; hops < 10; hops++)
        {
            var match = _ingredients!.FirstOrDefault(i => i.Id == currentId);

            if (match?.MergedIntoId is not { Length: > 0 } next)
            {
                break;
            }

            currentId = next;
        }

        return currentId;
    }

    private async Task EnsureUnitAsync(string? unit, CancellationToken ct)
    {
        var nameLower = UnitDefinition.Normalize(unit);

        if (nameLower.Length == 0)
        {
            return;
        }

        // A plural form typed by the user must not become a unit of its own.
        if (_units!.Any(u => u.Matches(nameLower)))
        {
            return;
        }

        // The document id is the normalized name, which makes the write idempotent.
        await interop.SetDocumentAsync($"units/{nameLower}", new
        {
            name = nameLower,
            nameLower
        }, ct: ct);

        _units!.Add(new UnitDefinition { Id = nameLower, Name = nameLower });
    }

    private async Task EnsureLoadedAsync(CancellationToken ct)
    {
        if (_ingredients is not null && _units is not null && _tags is not null)
        {
            return;
        }

        await _loadLock.WaitAsync(ct);

        try
        {
            if (_ingredients is null)
            {
                var documents = await interop.QueryAsync<IngredientDocument>(
                    "ingredients", new FirestoreQuery { OrderBy = "nameLower" }, ct);

                _ingredients = documents.Select(d => d.ToModel()).ToList();
            }

            if (_units is null)
            {
                var documents = await interop.QueryAsync<UnitDocument>(
                    "units", new FirestoreQuery { OrderBy = "nameLower" }, ct);

                _units = documents
                    .Where(d => !string.IsNullOrWhiteSpace(d.Name ?? d.Id))
                    .Select(d => new UnitDefinition
                    {
                        Id = d.Id,
                        Name = d.Name ?? d.Id,
                        Plural = string.IsNullOrWhiteSpace(d.Plural) ? null : d.Plural
                    })
                    .ToList();
            }

            if (_tags is null)
            {
                var documents = await interop.QueryAsync<TagDocument>(
                    "tags", new FirestoreQuery { OrderBy = "nameLower" }, ct);

                // The built-in tags are always available, custom ones are appended.
                _tags = IngredientTags.All
                    .Concat(documents.Select(d => d.NameLower ?? d.Name ?? d.Id))
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.Trim().ToLowerInvariant())
                    .Distinct()
                    .ToList();
            }
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private void Invalidate()
    {
        _ingredients = null;
        _units = null;
        _tags = null;
        Changed?.Invoke();
    }
}
