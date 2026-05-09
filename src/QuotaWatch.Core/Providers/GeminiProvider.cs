using QuotaWatch.Core.Collectors.Interactive;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers;

public class GeminiProvider : BaseQuotaProvider
{
    public override string Id => "gemini";
    public override string DisplayName => "Gemini CLI";

    private readonly GeminiInteractiveCollector _collector = new();

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_API_KEY")))
        {
            _auth = new AuthInfo(AuthMode.ApiKey);
            return await Task.FromResult(_auth);
        }

        _auth = new AuthInfo(AuthMode.Unknown);
        return await Task.FromResult(_auth);
    }

    protected override async Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
            throw new InvalidOperationException("Snapshot not initialized");

        var result = await _collector.CollectAsync(Id, DisplayName, _auth!, cancellationToken).ConfigureAwait(false);

        if (!result.Success || result.Snapshot == null)
        {
            _snapshot.Status = ProviderStatus.NoData;
            _snapshot.ErrorMessage = result.ErrorMessage;
            return;
        }

        ApplyResult(_snapshot, result.Snapshot);
    }

    private static void ApplyResult(ProviderSnapshot target, ProviderSnapshot source)
    {
        target.Windows.Clear();
        target.Windows.AddRange(source.Windows);
        target.Confidence = source.Confidence;
        target.LastRefresh = source.LastRefresh;
        target.Status = source.Status;
        target.Source = source.Source;
        target.Risk = source.Risk;
    }
}
