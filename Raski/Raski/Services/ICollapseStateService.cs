namespace Raski.Services;

/// <summary>Remembers on this device which sections the user has collapsed or expanded.</summary>
public interface ICollapseStateService
{
    /// <summary>The user's explicit choices in a scope, keyed by section: true when collapsed.</summary>
    Task<IReadOnlyDictionary<string, bool>> GetAsync(string scope, CancellationToken ct = default);

    Task SaveAsync(string scope, IReadOnlyDictionary<string, bool> choices, CancellationToken ct = default);
}
