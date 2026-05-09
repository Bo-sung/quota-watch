namespace QuotaWatch.Core.Models;

public class ProviderSnapshot
{
    public string Id { get; set; }
    public string DisplayName { get; set; }
    public AuthInfo Auth { get; set; }
    public ConfidenceLevel Confidence { get; set; }
    public DateTime? LastRefresh { get; set; }
    public ProviderStatus Status { get; set; }
    public List<UsageWindow> Windows { get; set; }
    public string? ErrorMessage { get; set; }
    public CollectionSource Source { get; set; }
    public RiskLevel Risk { get; set; }

    public ProviderSnapshot(string id, string displayName, AuthInfo auth)
    {
        Id = id;
        DisplayName = displayName;
        Auth = auth;
        Confidence = ConfidenceLevel.Unknown;
        Status = ProviderStatus.Ok;
        Windows = new List<UsageWindow>();
        Source = CollectionSource.Unknown;
        Risk = RiskLevel.Unknown;
    }
}
