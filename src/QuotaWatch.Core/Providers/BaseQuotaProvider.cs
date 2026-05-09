using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers;

public abstract class BaseQuotaProvider : IQuotaProvider
{
    public abstract string Id { get; }
    public abstract string DisplayName { get; }

    protected AuthInfo? _auth;
    protected ProviderSnapshot? _snapshot;

    public virtual async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        _auth ??= new AuthInfo(AuthMode.Unknown);
        return await Task.FromResult(_auth);
    }

    public virtual async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_auth == null)
        {
            _auth = await DetectAuthAsync(cancellationToken);
        }

        _snapshot = new ProviderSnapshot(Id, DisplayName, _auth);
        await OnRefreshAsync(cancellationToken);
    }

    protected virtual Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public async Task<ProviderSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
        {
            await RefreshAsync(cancellationToken);
        }

        return _snapshot!;
    }
}
