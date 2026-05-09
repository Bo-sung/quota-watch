namespace QuotaWatch.Core.Models;

public sealed class CollectionResult
{
    public bool Success { get; init; }
    public CollectionSource Source { get; init; }
    public ConfidenceLevel Confidence { get; init; }
    public string RawOutput { get; init; } = string.Empty;
    public ProviderSnapshot? Snapshot { get; init; }
    public string? ErrorMessage { get; init; }

    public static CollectionResult Ok(
        CollectionSource source,
        ConfidenceLevel confidence,
        ProviderSnapshot snapshot,
        string rawOutput) => new()
    {
        Success = true,
        Source = source,
        Confidence = confidence,
        Snapshot = snapshot,
        RawOutput = rawOutput
    };

    public static CollectionResult Fail(
        CollectionSource source,
        string errorMessage) => new()
    {
        Success = false,
        Source = source,
        Confidence = ConfidenceLevel.Unknown,
        ErrorMessage = errorMessage
    };
}
