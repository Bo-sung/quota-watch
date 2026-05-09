using QuotaWatch.Core.Models;
using QuotaWatch.Core.Providers;
using System.Text.Json;

namespace QuotaWatch.Cli.Commands;

public class ShowCommand
{
    public static async Task<int> ExecuteAsync(bool jsonOutput)
    {
        var registry = new ProviderRegistry();
        var snapshot = new QuotaWatchSnapshot();

        var providers = registry.GetAllProviders();
        foreach (var provider in providers)
        {
            try
            {
                var providerSnapshot = await provider.GetSnapshotAsync();
                snapshot.Providers.Add(providerSnapshot);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error getting snapshot for {provider.DisplayName}: {ex.Message}");
                return 1;
            }
        }

        if (jsonOutput)
        {
            OutputAsJson(snapshot);
        }
        else
        {
            OutputAsText(snapshot);
        }

        return 0;
    }

    private static void OutputAsText(QuotaWatchSnapshot snapshot)
    {
        foreach (var provider in snapshot.Providers)
        {
            Console.WriteLine(provider.DisplayName);
            Console.WriteLine($"  source      {GetSourceDisplay(provider.Source)}");
            Console.WriteLine($"  auth        {GetAuthModeDisplay(provider.Auth.Mode)}");

            foreach (var window in provider.Windows)
            {
                Console.WriteLine($"  {window.Label,-11} {window.UsedPercent}%{(window.Estimated ? " estimated" : "")}");
            }

            Console.WriteLine($"  risk        {GetRiskDisplay(provider.Risk)}");
            Console.WriteLine($"  confidence  {GetConfidenceDisplay(provider.Confidence)}");

            if (provider.LastRefresh.HasValue)
            {
                var elapsed = DateTime.UtcNow - provider.LastRefresh.Value;
                var timeStr = FormatElapsed(elapsed);
                Console.WriteLine($"  refresh     {timeStr}");
            }

            Console.WriteLine();
        }
    }

    private static void OutputAsJson(QuotaWatchSnapshot snapshot)
    {
        var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        });
        Console.WriteLine(json);
    }

    private static string GetSourceDisplay(CollectionSource source) =>
        source switch
        {
            CollectionSource.InteractiveSession => "interactive-session",
            CollectionSource.LocalLogs => "local-logs",
            CollectionSource.ConfigEstimate => "config-estimate",
            _ => "unknown"
        };

    private static string GetAuthModeDisplay(AuthMode mode) =>
        mode switch
        {
            AuthMode.ApiKey => "API Key",
            AuthMode.OAuth => "Google OAuth",
            AuthMode.Subscription => "Subscription",
            AuthMode.SessionToken => "Session Token",
            _ => "Unknown"
        };

    private static string GetRiskDisplay(RiskLevel risk) =>
        risk switch
        {
            RiskLevel.Critical => "critical",
            RiskLevel.High => "high",
            RiskLevel.Medium => "medium",
            RiskLevel.Low => "low",
            _ => "unknown"
        };

    private static string GetConfidenceDisplay(ConfidenceLevel level) =>
        level switch
        {
            ConfidenceLevel.High => "high",
            ConfidenceLevel.Estimated => "estimated",
            ConfidenceLevel.Low => "low",
            _ => "unknown"
        };

    private static string FormatElapsed(TimeSpan elapsed)
    {
        if (elapsed.TotalSeconds < 60)
            return $"{elapsed.TotalSeconds:F0}s ago";
        if (elapsed.TotalMinutes < 60)
            return $"{elapsed.TotalMinutes:F0}m ago";
        if (elapsed.TotalHours < 24)
            return $"{elapsed.TotalHours:F0}h ago";

        return $"{elapsed.TotalDays:F0}d ago";
    }
}
