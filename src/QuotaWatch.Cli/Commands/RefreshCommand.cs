using QuotaWatch.Core.Providers;

namespace QuotaWatch.Cli.Commands;

public class RefreshCommand
{
    public static async Task<int> ExecuteAsync(string? provider)
    {
        var registry = new ProviderRegistry();

        if (!string.IsNullOrEmpty(provider))
        {
            return await RefreshSingleAsync(registry, provider);
        }

        return await RefreshAllAsync(registry);
    }

    private static async Task<int> RefreshSingleAsync(ProviderRegistry registry, string providerId)
    {
        var provider = registry.GetProvider(providerId);
        if (provider == null)
        {
            Console.Error.WriteLine($"Provider not found: {providerId}");
            return 1;
        }

        try
        {
            await provider.RefreshAsync();
            Console.WriteLine($"Refreshed {provider.DisplayName}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error refreshing {provider.DisplayName}: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> RefreshAllAsync(ProviderRegistry registry)
    {
        var providers = registry.GetAllProviders().ToList();
        var failed = new List<string>();

        foreach (var provider in providers)
        {
            try
            {
                await provider.RefreshAsync();
                Console.WriteLine($"Refreshed {provider.DisplayName}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error refreshing {provider.DisplayName}: {ex.Message}");
                failed.Add(provider.DisplayName);
            }
        }

        return failed.Count > 0 ? 1 : 0;
    }
}
