using System.Text.RegularExpressions;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Parsers;

public sealed class GeminiOutputParser : IOutputParser
{
    private static readonly Regex DailyPattern =
        new(@"daily\s*(?:usage|limit|requests?)?\s*:\s*(?<used>\d+)\s*/\s*(?<total>\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RpmPattern =
        new(@"rpm\s*:\s*(?<used>\d+)\s*/\s*(?<total>\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex DailyPctPattern =
        new(@"(?<pct>\d+)%\s*(?:of\s+)?daily", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public ParseResult Parse(string rawOutput, string providerId, string displayName)
    {
        var clean = AnsiStripper.Strip(rawOutput);
        var windows = new List<UsageWindow>();

        var dailyPct = ParseRatio(clean, DailyPattern) ?? ParsePercent(clean, DailyPctPattern);
        if (dailyPct.HasValue)
        {
            windows.Add(new UsageWindow("daily", "day",
                dailyPct.Value, 100 - dailyPct.Value, estimated: true));
        }

        var rpmPct = ParseRatio(clean, RpmPattern);
        if (rpmPct.HasValue)
        {
            windows.Add(new UsageWindow("rpm", "rpm",
                rpmPct.Value, 100 - rpmPct.Value, estimated: true));
        }

        if (windows.Count == 0)
        {
            return new ParseResult
            {
                Success = false,
                ErrorMessage = $"No Gemini usage data found. Snippet: {clean[..Math.Min(200, clean.Length)]}"
            };
        }

        return new ParseResult
        {
            Success = true,
            Windows = windows,
            Confidence = ConfidenceLevel.Estimated
        };
    }

    private int? ParseRatio(string text, Regex pattern)
    {
        var m = pattern.Match(text);
        if (m.Success &&
            long.TryParse(m.Groups["used"].Value, out var used) &&
            long.TryParse(m.Groups["total"].Value, out var total) && total > 0)
        {
            return (int)Math.Min(100, Math.Round(used * 100.0 / total));
        }
        return null;
    }

    private int? ParsePercent(string text, Regex pattern)
    {
        var m = pattern.Match(text);
        if (m.Success && int.TryParse(m.Groups["pct"].Value, out var pct))
            return Math.Clamp(pct, 0, 100);
        return null;
    }
}
