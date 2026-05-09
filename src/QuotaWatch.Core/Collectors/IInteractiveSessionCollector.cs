using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Collectors;

public interface IInteractiveSessionCollector
{
    string ProviderId { get; }

    Task<CollectionResult> CollectAsync(
        string providerId,
        string displayName,
        AuthInfo auth,
        CancellationToken ct = default);
}
