using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers.MockProviders;

public class MockClaudeProvider : BaseQuotaProvider
{
    public override string Id => "claude";
    public override string DisplayName => "Claude Code";

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        _auth = new AuthInfo(AuthMode.Subscription);
        return await Task.FromResult(_auth);
    }

    protected override async Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
            throw new InvalidOperationException("Snapshot not initialized");

        _snapshot.Confidence = ConfidenceLevel.High;
        _snapshot.LastRefresh = DateTime.UtcNow;
        _snapshot.Status = ProviderStatus.Ok;

        _snapshot.Windows.Add(new UsageWindow(
            id: "five_hour",
            label: "5h",
            usedPercent: 72,
            leftPercent: 28,
            estimated: false
        ));

        _snapshot.Windows.Add(new UsageWindow(
            id: "weekly",
            label: "week",
            usedPercent: 41,
            leftPercent: 59,
            estimated: true
        ));

        await Task.CompletedTask;
    }
}
