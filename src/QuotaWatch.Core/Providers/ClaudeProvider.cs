using QuotaWatch.Core.Collectors.Interactive;
using QuotaWatch.Core.Collectors.Logs;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers;

public class ClaudeProvider : BaseQuotaProvider
{
    public override string Id => "claude";
    public override string DisplayName => "Claude Code";

    private readonly ClaudeInteractiveCollector _interactiveCollector = new();
    private readonly LocalLogCollector _logCollector = new();

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
        {
            _auth = new AuthInfo(AuthMode.ApiKey);
            return _auth;
        }

        var claudeDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");

        _auth = Directory.Exists(claudeDir)
            ? new AuthInfo(AuthMode.Subscription)
            : new AuthInfo(AuthMode.Unknown);

        return await Task.FromResult(_auth);
    }

    protected override async Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
            throw new InvalidOperationException("Snapshot not initialized");

        var result = await _interactiveCollector.CollectAsync(Id, DisplayName, _auth!, cancellationToken).ConfigureAwait(false);

        if (!result.Success)
        {
            result = await _logCollector.CollectClaudeAsync(Id, DisplayName, _auth!, cancellationToken).ConfigureAwait(false);
        }

        if (!result.Success || result.Snapshot == null)
        {
            _snapshot.Status = ProviderStatus.NoData;
            _snapshot.ErrorMessage = result.ErrorMessage;
            return;
        }

        var src = result.Snapshot;
        _snapshot.Windows.Clear();
        _snapshot.Windows.AddRange(src.Windows);
        _snapshot.Confidence = src.Confidence;
        _snapshot.LastRefresh = src.LastRefresh;
        _snapshot.Status = src.Status;
        _snapshot.Source = src.Source;
        _snapshot.Risk = src.Risk;
        _snapshot.ErrorMessage = null;
    }
}
