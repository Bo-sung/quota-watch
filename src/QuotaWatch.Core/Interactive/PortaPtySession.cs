using System.Text;
using Porta.Pty;

namespace QuotaWatch.Core.Interactive;

internal sealed class PortaPtySession : IPtySession
{
    private IPtyConnection? _pty;
    private StreamWriter? _writer;
    private StreamReader? _reader;
    private readonly StringBuilder _outputBuffer = new();
    private readonly CancellationTokenSource _readCts = new();

    public bool IsRunning => _pty != null && _reader != null;

    public async Task StartAsync(string executable, IReadOnlyList<string> args, CancellationToken ct = default)
    {
        var options = new PtyOptions
        {
            Name = "quota-watch",
            Cols = 220,
            Rows = 50,
            Cwd = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            App = executable,
            CommandLine = args.ToArray(),
            Environment = new Dictionary<string, string>
            {
                ["TERM"] = "xterm-256color",
                ["NO_COLOR"] = "1",
                ["FORCE_COLOR"] = "0",
                ["CI"] = "1",
            }
        };

        try
        {
            _pty = await PtyProvider.SpawnAsync(options, ct).ConfigureAwait(false);
            _writer = new StreamWriter(_pty.WriterStream, Encoding.UTF8) { AutoFlush = true };
            _reader = new StreamReader(_pty.ReaderStream, Encoding.UTF8);

            _ = ReadLoopAsync();
        }
        catch
        {
            _pty?.Dispose();
            _writer?.Dispose();
            _reader?.Dispose();
            throw;
        }
    }

    private async Task ReadLoopAsync()
    {
        if (_reader == null)
            return;

        var buffer = new char[4096];
        try
        {
            while (!_readCts.Token.IsCancellationRequested && _reader != null)
            {
                var count = await _reader.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                if (count == 0)
                    break;

                lock (_outputBuffer)
                    _outputBuffer.Append(buffer, 0, count);
            }
        }
        catch (OperationCanceledException) { }
        catch { }
    }

    public async Task SendLineAsync(string command, CancellationToken ct = default)
    {
        if (_writer == null)
            throw new InvalidOperationException("PTY not started");

        await _writer.WriteLineAsync(command).ConfigureAwait(false);
    }

    public async Task<string> ReadUntilAsync(
        Func<string, bool> predicate,
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                string current;
                lock (_outputBuffer)
                    current = _outputBuffer.ToString();

                if (predicate(current))
                    return current;

                await Task.Delay(50, cts.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) { }

        lock (_outputBuffer)
            return _outputBuffer.ToString();
    }

    public async Task<string> ReadAvailableAsync(TimeSpan timeout, CancellationToken ct = default)
    {
        await Task.Delay(timeout, ct).ConfigureAwait(false);

        lock (_outputBuffer)
            return _outputBuffer.ToString();
    }

    public async Task StopAsync(CancellationToken ct = default)
    {
        if (_pty == null)
            return;

        try
        {
            if (_writer != null)
            {
                await _writer.WriteLineAsync("/exit").ConfigureAwait(false);
                await Task.Delay(500, ct).ConfigureAwait(false);
            }
        }
        catch { }
    }

    public async ValueTask DisposeAsync()
    {
        _readCts.Cancel();
        _readCts.Dispose();

        try
        {
            await StopAsync().ConfigureAwait(false);
        }
        catch { }

        _writer?.Dispose();
        _reader?.Dispose();
        _pty?.Dispose();
    }
}
