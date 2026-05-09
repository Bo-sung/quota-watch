using QuotaWatch.Core.Providers.MockProviders;

namespace QuotaWatch.Core.Providers;

public class ProviderRegistry
{
    private readonly Dictionary<string, IQuotaProvider> _providers = new();

    public ProviderRegistry()
    {
        RegisterProvider(new MockClaudeProvider());
        RegisterProvider(new MockCodexProvider());
        RegisterProvider(new MockGeminiProvider());
    }

    public void RegisterProvider(IQuotaProvider provider)
    {
        _providers[provider.Id] = provider;
    }

    public IQuotaProvider? GetProvider(string id)
    {
        _providers.TryGetValue(id, out var provider);
        return provider;
    }

    public IEnumerable<IQuotaProvider> GetAllProviders()
    {
        return _providers.Values;
    }

    public IEnumerable<string> GetProviderIds()
    {
        return _providers.Keys;
    }
}
