using System.Text.RegularExpressions;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Parsers;

public sealed class CodexOutputParser : IOutputParser
{
    private static readonly Regex[] UsagePatterns = new[]
    {
        new Regex(@"usage\s*:\s*(?<used>[\d,]+)\s*tokens?\s*\(?(?<pct>\d+)%",
            RegexOptions.IgnoreCase | RegexOptions.Compiled),
        new Regex(@"requests?\s*:\s*(?<used>\d+)\s*/\s*(?<total>\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled),
        new Regex(@"(?<pct>\d+)%\s*of\s*quota", RegexOptions.IgnoreCase | RegexOptions.Compiled),
    };

    public ParseResult Parse(string rawOutput, string providerId, string displayName)
    {
        var clean = AnsiStripper.Strip(rawOutput);

        foreach (var pattern in UsagePatterns)
        {
            var m = pattern.Match(clean);
            if (!m.Success)
                continue;

            int pct;
            if (m.Groups["pct"].Success && int.TryParse(m.Groups["pct"].Value, out pct))
            {
                return BuildResult(Math.Clamp(pct, 0, 100), ConfidenceLevel.Estimated);
            }

            if (m.Groups["used"].Success && m.Groups["total"].Success)
            {
                var usedStr = m.Groups["used"].Value.Replace(",", "");
                var totalStr = m.Groups["total"].Value.Replace(",", "");
                if (long.TryParse(usedStr, out var used) &&
                    long.TryParse(totalStr, out var total) && total > 0)
                {
                    pct = (int)Math.Min(100, Math.Round(used * 100.0 / total));
                    return BuildResult(pct, ConfidenceLevel.Estimated);
                }
            }
        }

        return new ParseResult
        {
            Success = false,
            ErrorMessage = $"Could not parse Codex output. Snippet: {clean[..Math.Min(200, clean.Length)]}"
        };
    }

    private ParseResult BuildResult(int pct, ConfidenceLevel confidence) => new()
    {
        Success = true,
        Windows = new List<UsageWindow>
        {
            new UsageWindow("five_hour", "5h usage", pct, 100 - pct,
                estimated: confidence == ConfidenceLevel.Estimated),
        },
        Confidence = confidence
    };
}
