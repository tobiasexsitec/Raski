namespace Raski.Models;

public sealed class FeatureRequest
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string CreatedByUid { get; set; } = "";
    public string CreatedByName { get; set; } = "";
    public string CreatedByEmail { get; set; } = "";
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>The global admin who registered the request on the user's behalf; empty when the user sent it.</summary>
    public string RegisteredByUid { get; set; } = "";
}
