namespace Raski.Models;

public enum FeatureRequestState
{
    Received,
    Backlog,
    InProgress,
    Done,
    Released,
    Declined
}

/// <summary>What has happened to a feature request, derived from the backlog at build time.</summary>
public sealed record FeatureRequestStatus(
    FeatureRequestState State,
    IReadOnlyList<string> BacklogIds,
    string? Version = null,
    string? Reason = null)
{
    public static FeatureRequestStatus Received { get; } = new(FeatureRequestState.Received, []);
}
