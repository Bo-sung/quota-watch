using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Parsers;

public interface IOutputParser
{
    ParseResult Parse(string rawOutput, string providerId, string displayName);
}

public sealed class ParseResult
{
    public bool Success { get; init; }
    public List<UsageWindow> Windows { get; init; } = new();
    public AuthMode? DetectedAuthMode { get; init; }
    public ConfidenceLevel Confidence { get; init; } = ConfidenceLevel.Unknown;
    public string? ErrorMessage { get; init; }
}
