namespace QuotaWatch.Core.Interactive;

public sealed class MockPtySession : IPtySession
{
    private readonly Queue<string> _responses;
    private bool _started;

    public bool IsRunning => _started;

    public MockPtySession(params string[] responses)
    {
        _responses = new Queue<string>(responses);
    }

    public Task StartAsync(string executable, IReadOnlyList<string> args, CancellationToken ct = default)
    {
        _started = true;
        return Task.CompletedTask;
    }

    public Task SendLineAsync(string command, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<string> ReadUntilAsync(
        Func<string, bool> predicate,
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        var response = _responses.Count > 0
            ? _responses.Dequeue()
            : string.Empty;

        return Task.FromResult(response);
    }

    public Task<string> ReadAvailableAsync(TimeSpan timeout, CancellationToken ct = default)
    {
        var response = _responses.Count > 0
            ? _responses.Dequeue()
            : string.Empty;

        return Task.FromResult(response);
    }

    public Task StopAsync(CancellationToken ct = default)
    {
        _started = false;
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        _started = false;
        return ValueTask.CompletedTask;
    }
}
