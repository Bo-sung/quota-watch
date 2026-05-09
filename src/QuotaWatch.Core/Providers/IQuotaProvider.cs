using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers;

public interface IQuotaProvider
{
    string Id { get; }
    string DisplayName { get; }

    Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default);

    Task RefreshAsync(CancellationToken cancellationToken = default);

    Task<ProviderSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
