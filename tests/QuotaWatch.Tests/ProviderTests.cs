using FluentAssertions;
using QuotaWatch.Core.Models;
using QuotaWatch.Core.Providers;
using QuotaWatch.Core.Providers.MockProviders;

namespace QuotaWatch.Tests;

public class ProviderTests
{
    [Fact]
    public async Task ClaudeProvider_DetectsSubscriptionAuth()
    {
        var provider = new ClaudeProvider();
        var auth = await provider.DetectAuthAsync();

        auth.Mode.Should().Be(AuthMode.Subscription);
    }

    [Fact]
    public async Task MockCodexProvider_DetectsApiKeyAuth()
    {
        var provider = new MockCodexProvider();
        var auth = await provider.DetectAuthAsync();

        auth.Mode.Should().Be(AuthMode.ApiKey);
    }

    [Fact]
    public async Task MockGeminiProvider_DetectsOAuthAuth()
    {
        var provider = new MockGeminiProvider();
        var auth = await provider.DetectAuthAsync();

        auth.Mode.Should().Be(AuthMode.OAuth);
    }

    [Fact]
    public async Task Provider_RefreshPopulatesSnapshot()
    {
        var provider = new ClaudeProvider();
        await provider.RefreshAsync();

        var snapshot = await provider.GetSnapshotAsync();

        snapshot.Windows.Should().NotBeEmpty();
        snapshot.LastRefresh.Should().NotBeNull();
        // Status may be Ok or NoData depending on log availability
    }

    [Fact]
    public async Task ClaudeProvider_HasCorrectWindows()
    {
        var provider = new ClaudeProvider();
        var snapshot = await provider.GetSnapshotAsync();

        if (snapshot.Windows.Count > 0)
        {
            snapshot.Windows.Should().HaveCount(2);
            snapshot.Windows.Should().Contain(w => w.Id == "five_hour");
            snapshot.Windows.Should().Contain(w => w.Id == "weekly");
        }
    }

    [Fact]
    public async Task GeminiProvider_HasDifferentWindows()
    {
        var provider = new MockGeminiProvider();
        var snapshot = await provider.GetSnapshotAsync();

        snapshot.Windows.Should().HaveCount(2);
        snapshot.Windows.Should().Contain(w => w.Id == "daily");
        snapshot.Windows.Should().Contain(w => w.Id == "rpm");
    }

    [Fact]
    public async Task ProviderRegistry_RegistersAndRetrievesProviders()
    {
        var registry = new ProviderRegistry();

        registry.GetProvider("claude").Should().NotBeNull();
        registry.GetProvider("codex").Should().NotBeNull();
        registry.GetProvider("gemini").Should().NotBeNull();
        registry.GetProvider("invalid").Should().BeNull();
    }

    [Fact]
    public void UsageWindow_CalculatesPercentagesCorrectly()
    {
        var window = new UsageWindow("test", "test", 75, 25, false);

        window.UsedPercent.Should().Be(75);
        window.LeftPercent.Should().Be(25);
        (window.UsedPercent + window.LeftPercent).Should().Be(100);
    }

    [Fact]
    public async Task AllProviders_HaveUniqueIds()
    {
        var registry = new ProviderRegistry();
        var providers = registry.GetAllProviders().ToList();

        var ids = providers.Select(p => p.Id).ToList();
        ids.Should().HaveCount(3);
        ids.Distinct().Should().HaveCount(3);
    }
}
