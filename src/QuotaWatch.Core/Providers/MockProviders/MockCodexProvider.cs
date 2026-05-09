using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers.MockProviders;

public class MockCodexProvider : BaseQuotaProvider
{
    public override string Id => "codex";
    public override string DisplayName => "Codex CLI";

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        _auth = new AuthInfo(AuthMode.ApiKey);
        return await Task.FromResult(_auth);
    }

    protected override async Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
            throw new InvalidOperationException("Snapshot not initialized");

        _snapshot.Confidence = ConfidenceLevel.Estimated;
        _snapshot.LastRefresh = DateTime.UtcNow;
        _snapshot.Status = ProviderStatus.Ok;

        _snapshot.Windows.Add(new UsageWindow(
            id: "five_hour",
            label: "5h",
            usedPercent: 53,
            leftPercent: 47,
            estimated: true
        ));

        _snapshot.Windows.Add(new UsageWindow(
            id: "weekly",
            label: "week",
            usedPercent: 81,
            leftPercent: 19,
            estimated: true
        ));

        await Task.CompletedTask;
    }
}
