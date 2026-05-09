using System.Globalization;
using System.Text.RegularExpressions;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Parsers;

public sealed class ClaudeOutputParser : IOutputParser
{
    private const decimal MonthlySpendLimit = 20m;
    private const decimal FiveHourFraction = 5m / (24m * 30m);

    private static readonly Regex[] SessionPatterns = new[]
    {
        // "Current session\n████████████████                                   32% used"
        new Regex(@"Current\s+session\s+.*?(?<pct>\d+)%\s*used", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.Singleline),
        // "32% used" format
        new Regex(@"(?<pct>\d+)%\s*used", RegexOptions.IgnoreCase | RegexOptions.Compiled),
    };

    private static readonly Regex[] WeeklyPatterns = new[]
    {
        // "Current week (all models)\n████████████████▌                                  33% used"
        new Regex(@"Current\s+week\s+.*?(?<pct>\d+)%\s*used", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.Singleline),
    };

    private static readonly Regex[] CostPatterns = new[]
    {
        // "$1.15 / $20.00 spent"
        new Regex(@"\$(?<used>[\d.]+)\s*/\s*\$(?<limit>[\d.]+)\s*spent",
            RegexOptions.IgnoreCase | RegexOptions.Compiled),
        new Regex(@"(?:total|spent)\s*:\s*\$?(?<cost>[\d.]+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled),
    };

    private static readonly Regex[] FiveHourPatterns = new[]
    {
        new Regex(@"5.?h(?:our)?.*?:\s*(?<pct>\d+)%", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        new Regex(@"(?<pct>\d+)%\s*(?:of\s+)?5.?h", RegexOptions.IgnoreCase | RegexOptions.Compiled),
    };

    public ParseResult Parse(string rawOutput, string providerId, string displayName)
    {
        var clean = AnsiStripper.Strip(rawOutput);

        // 전략 1: Current session % (5h window)
        var sessionPct = TryMatchPercent(clean, SessionPatterns);
        if (sessionPct.HasValue)
        {
            var result = new ParseResult
            {
                Success = true,
                Windows = new List<UsageWindow>
                {
                    new UsageWindow("five_hour", "5h usage",
                        sessionPct.Value, 100 - sessionPct.Value, estimated: false)
                },
                Confidence = ConfidenceLevel.High
            };

            // 전략 2: Current week % (추가 창)
            var weeklyPct = TryMatchPercent(clean, WeeklyPatterns);
            if (weeklyPct.HasValue)
            {
                result.Windows.Add(new UsageWindow("weekly", "week",
                    weeklyPct.Value, 100 - weeklyPct.Value, estimated: false));
            }

            return result;
        }

        // 전략 3: Extra usage / monthly (fallback)
        var costData = TryMatchCostRatio(clean, CostPatterns);
        if (costData.HasValue)
        {
            var pct = (int)Math.Min(100, Math.Round(costData.Value * 100));
            return BuildResult(pct, ConfidenceLevel.Estimated);
        }

        return new ParseResult
        {
            Success = false,
            ErrorMessage = $"No recognizable usage data. First 200 chars: {clean[..Math.Min(200, clean.Length)]}"
        };
    }

    private ParseResult BuildResult(int fiveHourPercent, ConfidenceLevel confidence)
    {
        return new ParseResult
        {
            Success = true,
            Windows = new List<UsageWindow>
            {
                new UsageWindow("five_hour", "5h usage",
                    fiveHourPercent, 100 - fiveHourPercent,
                    estimated: confidence == ConfidenceLevel.Estimated)
            },
            Confidence = confidence
        };
    }

    private int? TryMatchPercent(string text, Regex[] patterns)
    {
        foreach (var p in patterns)
        {
            var m = p.Match(text);
            if (m.Success && int.TryParse(m.Groups["pct"].Value, out var pct))
                return Math.Clamp(pct, 0, 100);
        }
        return null;
    }

    private decimal? TryMatchCost(string text, Regex[] patterns)
    {
        foreach (var p in patterns)
        {
            var m = p.Match(text);
            if (m.Success && decimal.TryParse(m.Groups["cost"].Value,
                System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var cost))
                return cost;
        }
        return null;
    }

    private decimal? TryMatchCostRatio(string text, Regex[] patterns)
    {
        foreach (var p in patterns)
        {
            var m = p.Match(text);
            if (m.Success &&
                decimal.TryParse(m.Groups["used"].Value,
                    System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var used) &&
                decimal.TryParse(m.Groups["limit"].Value,
                    System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var limit) &&
                limit > 0)
            {
                return used / limit;
            }
        }
        return null;
    }
}
