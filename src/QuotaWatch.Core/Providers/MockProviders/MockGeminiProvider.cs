using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers.MockProviders;

public class MockGeminiProvider : BaseQuotaProvider
{
    public override string Id => "gemini";
    public override string DisplayName => "Gemini CLI";

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        _auth = new AuthInfo(AuthMode.OAuth);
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
            id: "daily",
            label: "day",
            usedPercent: 32,
            leftPercent: 68,
            estimated: true
        ));

        _snapshot.Windows.Add(new UsageWindow(
            id: "rpm",
            label: "rpm",
            usedPercent: 20,
            leftPercent: 80,
            estimated: true
        ));

        await Task.CompletedTask;
    }
}
