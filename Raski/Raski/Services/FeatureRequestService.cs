using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class FeatureRequestService(FirebaseInterop interop, IAuthService authService, HttpClient http) : IFeatureRequestService
{
    private const string Collection = "featureRequests";

    // Generated from the backlog at build time by tools/feature-request-status.
    private const string StatusFile = "feature-request-status.json";

    private IReadOnlyDictionary<string, FeatureRequestStatus>? statuses;

    public async Task SubmitAsync(string title, string description, CancellationToken ct = default)
    {
        var user = authService.Current ?? throw new InvalidOperationException("Ingen inloggad användare.");

        await interop.AddDocumentAsync(Collection, new
        {
            title = title.Trim(),
            description = description.Trim(),
            createdByUid = user.Uid,
            createdByName = user.DisplayName,
            createdByEmail = user.Email,
            createdAt = FirestoreFormat.UtcNow()
        }, ct);
    }

    public async Task<FeatureRequest> SubmitForUserAsync(UserProfile user, string title, string description, CancellationToken ct = default)
    {
        var admin = authService.Current ?? throw new InvalidOperationException("Ingen inloggad användare.");

        var request = new FeatureRequest
        {
            Title = title.Trim(),
            Description = description.Trim(),
            CreatedByUid = user.Uid,
            CreatedByName = user.DisplayName,
            CreatedByEmail = user.Email,
            CreatedAt = DateTimeOffset.UtcNow,
            RegisteredByUid = admin.Uid
        };

        // The security rules only accept another user's uid from a global admin who signs the request.
        request.Id = await interop.AddDocumentAsync(Collection, new
        {
            title = request.Title,
            description = request.Description,
            createdByUid = request.CreatedByUid,
            createdByName = request.CreatedByName,
            createdByEmail = request.CreatedByEmail,
            createdAt = request.CreatedAt.Value.ToString("O", CultureInfo.InvariantCulture),
            registeredByUid = request.RegisteredByUid
        }, ct);

        return request;
    }

    public async Task<IReadOnlyList<FeatureRequest>> GetAllAsync(CancellationToken ct = default) =>
        NewestFirst(await interop.QueryAsync<FeatureRequestDocument>(Collection, null, ct));

    public async Task<IReadOnlyList<FeatureRequest>> GetMineAsync(CancellationToken ct = default)
    {
        var user = authService.Current ?? throw new InvalidOperationException("Ingen inloggad användare.");

        // The security rules only allow this query because it filters on the user's own uid.
        var query = new FirestoreQuery { Where = [FirestoreFilter.Equal("createdByUid", user.Uid)] };
        return NewestFirst(await interop.QueryAsync<FeatureRequestDocument>(Collection, query, ct));
    }

    public async Task<FeatureRequestStatus> GetStatusAsync(string requestId, CancellationToken ct = default)
    {
        statuses ??= await LoadStatusesAsync(ct);
        return statuses.GetValueOrDefault(requestId) ?? FeatureRequestStatus.Received;
    }

    private static List<FeatureRequest> NewestFirst(IEnumerable<FeatureRequestDocument> documents) =>
        [.. documents
            .Select(d => d.ToModel())
            .OrderByDescending(r => r.CreatedAt ?? DateTimeOffset.MinValue)];

    private async Task<IReadOnlyDictionary<string, FeatureRequestStatus>> LoadStatusesAsync(CancellationToken ct)
    {
        try
        {
            var file = await http.GetFromJsonAsync<StatusFileDocument>(StatusFile, ct);
            return (file?.Requests ?? []).ToDictionary(p => p.Key, p => p.Value.ToModel());
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // Without the file every request simply shows as received.
            return new Dictionary<string, FeatureRequestStatus>();
        }
    }

    private sealed class StatusFileDocument
    {
        [JsonPropertyName("requests")] public Dictionary<string, StatusDocument>? Requests { get; set; }
    }

    private sealed class StatusDocument
    {
        [JsonPropertyName("state")] public string? State { get; set; }
        [JsonPropertyName("items")] public List<string>? Items { get; set; }
        [JsonPropertyName("version")] public string? Version { get; set; }
        [JsonPropertyName("reason")] public string? Reason { get; set; }

        public FeatureRequestStatus ToModel() => new(
            State switch
            {
                "backlog" => FeatureRequestState.Backlog,
                "inProgress" => FeatureRequestState.InProgress,
                "done" => FeatureRequestState.Done,
                "released" => FeatureRequestState.Released,
                "declined" => FeatureRequestState.Declined,
                _ => FeatureRequestState.Received
            },
            Items ?? [],
            Version,
            Reason);
    }
}
