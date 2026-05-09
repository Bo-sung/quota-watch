namespace QuotaWatch.Core.Interactive;

public interface IPtySession : IAsyncDisposable
{
    bool IsRunning { get; }

    Task StartAsync(
        string executable,
        IReadOnlyList<string> args,
        CancellationToken ct = default);

    Task SendLineAsync(string command, CancellationToken ct = default);

    Task<string> ReadUntilAsync(
        Func<string, bool> predicate,
        TimeSpan timeout,
        CancellationToken ct = default);

    Task<string> ReadAvailableAsync(TimeSpan timeout, CancellationToken ct = default);

    Task StopAsync(CancellationToken ct = default);
}
