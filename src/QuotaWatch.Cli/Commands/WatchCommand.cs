using QuotaWatch.Core.Providers;

namespace QuotaWatch.Cli.Commands;

public class WatchCommand
{
    public static async Task<int> ExecuteAsync(string? provider, int intervalSeconds = 60)
    {
        var registry = new ProviderRegistry();

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                Console.Clear();
                Console.WriteLine($"Watching... (Ctrl+C to exit) - Updated at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine();

                await ShowCommand.ExecuteAsync(false);

                try
                {
                    await Task.Delay(intervalSeconds * 1000, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error in watch mode: {ex.Message}");
            return 1;
        }
    }
}
