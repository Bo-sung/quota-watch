namespace QuotaWatch.Core.Interactive;

public sealed class InteractiveCommand
{
    public string Executable { get; init; } = string.Empty;
    public IReadOnlyList<string> Args { get; init; } = Array.Empty<string>();
    public string UsageCommand { get; init; } = string.Empty;
    public string StatusCommand { get; init; } = string.Empty;
    public string ExitCommand { get; init; } = string.Empty;
    public TimeSpan StartupTimeout { get; init; } = TimeSpan.FromSeconds(15);
    public TimeSpan CommandTimeout { get; init; } = TimeSpan.FromSeconds(10);
}
