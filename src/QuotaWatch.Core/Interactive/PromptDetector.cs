namespace QuotaWatch.Core.Interactive;

public sealed class PromptDetector
{
    private readonly Func<string, bool> _isReady;

    private PromptDetector(Func<string, bool> isReady)
    {
        _isReady = isReady;
    }

    public bool IsReady(string output) => _isReady(output);

    public static PromptDetector ForClaude() =>
        new(output =>
            output.Contains("> ") ||
            output.Contains("? ") ||
            output.Contains("Esc to cancel") ||
            output.Contains("❯ ") ||
            output.EndsWith("$ ")
        );

    public static PromptDetector ForCodex() =>
        new(output =>
            output.Contains("> ") ||
            output.Contains("codex> ")
        );

    public static PromptDetector ForGemini() =>
        new(output =>
            output.Contains("> ") ||
            output.Contains("gemini> ")
        );
}
