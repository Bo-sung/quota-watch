using QuotaWatch.Core.Interactive;
using QuotaWatch.Core.Parsers;

namespace QuotaWatch.Core.Collectors.Interactive;

public sealed class GeminiInteractiveCollector : InteractiveSessionCollector
{
    public override string ProviderId => "gemini";

    protected override InteractiveCommand Command { get; } = new InteractiveCommand
    {
        Executable = "gemini",
        Args = Array.Empty<string>(),
        UsageCommand = "/stats",
        ExitCommand = "/quit",
        StartupTimeout = TimeSpan.FromSeconds(15),
        CommandTimeout = TimeSpan.FromSeconds(10)
    };

    protected override IOutputParser Parser { get; } = new GeminiOutputParser();
    protected override PromptDetector PromptDetector { get; } = PromptDetector.ForGemini();
}
