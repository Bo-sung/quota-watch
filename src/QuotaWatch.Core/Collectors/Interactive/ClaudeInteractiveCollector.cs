using QuotaWatch.Core.Interactive;
using QuotaWatch.Core.Parsers;

namespace QuotaWatch.Core.Collectors.Interactive;

public sealed class ClaudeInteractiveCollector : InteractiveSessionCollector
{
    public override string ProviderId => "claude";

    protected override InteractiveCommand Command { get; } = new InteractiveCommand
    {
        Executable = "claude",
        Args = Array.Empty<string>(),
        UsageCommand = "/usage",
        ExitCommand = "/exit",
        StartupTimeout = TimeSpan.FromSeconds(15),
        CommandTimeout = TimeSpan.FromSeconds(10)
    };

    protected override IOutputParser Parser { get; } = new ClaudeOutputParser();
    protected override PromptDetector PromptDetector { get; } = PromptDetector.ForClaude();
}
