using System.Text.Json;
using Microsoft.JSInterop;

namespace Raski.Services;

/// <summary>
/// Stores collapse choices in localStorage rather than Firestore: they describe how one
/// screen is used, so they should not follow the user to another device.
/// </summary>
public sealed class CollapseStateService(IJSRuntime jsRuntime) : ICollapseStateService, IAsyncDisposable
{
    private const string KeyPrefix = "raski-collapsed:";

    private readonly SemaphoreSlim _initLock = new(1, 1);
    private IJSObjectReference? _module;

    public async Task<IReadOnlyDictionary<string, bool>> GetAsync(string scope, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            var json = await module.InvokeAsync<string?>("getItem", ct, KeyPrefix + scope);

            if (!string.IsNullOrEmpty(json))
            {
                return JsonSerializer.Deserialize<Dictionary<string, bool>>(json) ?? new();
            }
        }
        catch (Exception ex) when (ex is JsonException or JSException)
        {
            // A broken or unreadable value just means starting from the defaults.
        }

        return new Dictionary<string, bool>();
    }

    public async Task SaveAsync(string scope, IReadOnlyDictionary<string, bool> choices, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("setItem", ct, KeyPrefix + scope, JsonSerializer.Serialize(choices));
        }
        catch (JSException)
        {
            // The choice still applies on screen; it is only not remembered.
        }
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken ct)
    {
        if (_module is not null)
        {
            return _module;
        }

        await _initLock.WaitAsync(ct);

        try
        {
            _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", ct, "./js/storage-interop.js");
        }
        finally
        {
            _initLock.Release();
        }

        return _module;
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
        }
    }
}
