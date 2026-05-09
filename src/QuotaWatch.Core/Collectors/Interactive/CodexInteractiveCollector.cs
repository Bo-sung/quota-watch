using QuotaWatch.Core.Interactive;
using QuotaWatch.Core.Parsers;

namespace QuotaWatch.Core.Collectors.Interactive;

public sealed class CodexInteractiveCollector : InteractiveSessionCollector
{
    public override string ProviderId => "codex";

    protected override InteractiveCommand Command { get; } = new InteractiveCommand
    {
        Executable = "codex",
        Args = Array.Empty<string>(),
        UsageCommand = "/status",
        ExitCommand = "/quit",
        StartupTimeout = TimeSpan.FromSeconds(15),
        CommandTimeout = TimeSpan.FromSeconds(10)
    };

    protected override IOutputParser Parser { get; } = new CodexOutputParser();
    protected override PromptDetector PromptDetector { get; } = PromptDetector.ForCodex();
}
