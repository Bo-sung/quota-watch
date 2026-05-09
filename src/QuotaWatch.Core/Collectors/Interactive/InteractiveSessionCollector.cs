using System.Diagnostics;
using QuotaWatch.Core.Interactive;
using QuotaWatch.Core.Models;
using QuotaWatch.Core.Parsers;

namespace QuotaWatch.Core.Collectors.Interactive;

public abstract class InteractiveSessionCollector : IInteractiveSessionCollector
{
    public abstract string ProviderId { get; }
    protected abstract InteractiveCommand Command { get; }
    protected abstract IOutputParser Parser { get; }
    protected abstract PromptDetector PromptDetector { get; }

    public async Task<CollectionResult> CollectAsync(
        string providerId,
        string displayName,
        AuthInfo auth,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(Command.StartupTimeout + Command.CommandTimeout + TimeSpan.FromSeconds(5));

        IPtySession? session = null;
        var sw = Stopwatch.StartNew();

        try
        {
            session = CreatePtySession();
            await session.StartAsync(Command.Executable, Command.Args, cts.Token).ConfigureAwait(false);

            var startupOutput = await session.ReadUntilAsync(
                PromptDetector.IsReady,
                Command.StartupTimeout,
                cts.Token).ConfigureAwait(false);

            string rawOutput;

            if (!string.IsNullOrEmpty(Command.UsageCommand))
            {
                await session.SendLineAsync(Command.UsageCommand, cts.Token).ConfigureAwait(false);
                rawOutput = await session.ReadUntilAsync(
                    PromptDetector.IsReady,
                    Command.CommandTimeout,
                    cts.Token).ConfigureAwait(false);
            }
            else
            {
                rawOutput = startupOutput;
            }

            await SafeExitAsync(session, cts.Token).ConfigureAwait(false);
            sw.Stop();

            var parseResult = Parser.Parse(rawOutput, providerId, displayName);
            if (!parseResult.Success)
            {
                return CollectionResult.Fail(
                    CollectionSource.InteractiveSession,
                    parseResult.ErrorMessage ?? "Parse failed");
            }

            var snapshot = BuildSnapshot(providerId, displayName, auth, parseResult,
                CollectionSource.InteractiveSession);

            return CollectionResult.Ok(
                CollectionSource.InteractiveSession,
                parseResult.Confidence,
                snapshot,
                rawOutput);
        }
        catch (OperationCanceledException)
        {
            sw.Stop();
            return CollectionResult.Fail(
                CollectionSource.InteractiveSession,
                $"Timeout after {sw.Elapsed.TotalSeconds:F1}s");
        }
        catch (Exception ex)
        {
            return CollectionResult.Fail(
                CollectionSource.InteractiveSession,
                $"{ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            if (session != null)
            {
                try
                {
                    await session.StopAsync(CancellationToken.None).ConfigureAwait(false);
                }
                catch { }

                await session.DisposeAsync().ConfigureAwait(false);
            }
        }
    }

    protected virtual IPtySession CreatePtySession()
    {
        return new PortaPtySession();
    }

    private async Task SafeExitAsync(IPtySession session, CancellationToken ct)
    {
        try
        {
            if (!string.IsNullOrEmpty(Command.ExitCommand))
            {
                await session.SendLineAsync(Command.ExitCommand, ct).ConfigureAwait(false);
            }

            await session.ReadAvailableAsync(TimeSpan.FromSeconds(2), ct).ConfigureAwait(false);
        }
        catch { }
    }

    private static ProviderSnapshot BuildSnapshot(
        string id, string displayName, AuthInfo auth,
        ParseResult parseResult, CollectionSource source)
    {
        var snapshot = new ProviderSnapshot(id, displayName, auth)
        {
            Confidence = parseResult.Confidence,
            LastRefresh = DateTime.UtcNow,
            Status = ProviderStatus.Ok,
            Source = source,
        };

        snapshot.Windows.AddRange(parseResult.Windows);

        var maxUsed = snapshot.Windows.Count > 0
            ? snapshot.Windows.Max(w => w.UsedPercent)
            : 0;

        snapshot.Risk = maxUsed switch
        {
            >= 91 => RiskLevel.Critical,
            >= 76 => RiskLevel.High,
            >= 51 => RiskLevel.Medium,
            >= 1 => RiskLevel.Low,
            _ => RiskLevel.Unknown
        };

        return snapshot;
    }
}
