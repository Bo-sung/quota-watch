using System.Text.Json;
using QuotaWatch.Core.Models;

namespace QuotaWatch.Core.Providers;

public class ClaudeProvider : BaseQuotaProvider
{
    public override string Id => "claude";
    public override string DisplayName => "Claude Code";

    private const long DefaultFiveHourLimit = 1_000_000;  // tokens
    private const long DefaultWeeklyLimit = 5_000_000;   // tokens

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default)
    {
        // Claude Code는 항상 Subscription (VSCode Extension)
        _auth = new AuthInfo(AuthMode.Subscription);
        return await Task.FromResult(_auth);
    }

    protected override async Task OnRefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot == null)
            throw new InvalidOperationException("Snapshot not initialized");

        try
        {
            var logFiles = GetLogFiles();
            if (logFiles.Count == 0)
            {
                _snapshot.Status = ProviderStatus.NoData;
                _snapshot.ErrorMessage = "No Claude Code logs found";
                return;
            }

            var now = DateTime.UtcNow;
            var fiveHoursAgo = now.AddHours(-5);
            var weekAgo = now.AddDays(-7);

            var fiveHourTokens = 0L;
            var weeklyTokens = 0L;

            foreach (var logFile in logFiles)
            {
                try
                {
                    using var reader = new StreamReader(logFile);
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        try
                        {
                            var doc = JsonDocument.Parse(line);
                            var root = doc.RootElement;

                            if (!root.TryGetProperty("timestamp", out var timestampEl) ||
                                !root.TryGetProperty("type", out var typeEl))
                                continue;

                            if (!DateTime.TryParse(timestampEl.GetString(), out var timestamp))
                                continue;

                            // Only count assistant messages (responses)
                            if (typeEl.GetString() != "assistant")
                                continue;

                            if (root.TryGetProperty("message", out var message) &&
                                message.TryGetProperty("usage", out var usage) &&
                                usage.TryGetProperty("output_tokens", out var outputTokens))
                            {
                                var tokens = outputTokens.GetInt64();

                                if (timestamp >= fiveHoursAgo)
                                    fiveHourTokens += tokens;

                                if (timestamp >= weekAgo)
                                    weeklyTokens += tokens;
                            }
                        }
                        catch
                        {
                            // Skip malformed lines
                            continue;
                        }
                    }
                }
                catch
                {
                    // Continue with other files
                }
            }

            // Calculate percentages
            var fiveHourPercent = (int)Math.Min(100, (fiveHourTokens * 100) / DefaultFiveHourLimit);
            var weeklyPercent = (int)Math.Min(100, (weeklyTokens * 100) / DefaultWeeklyLimit);

            _snapshot.Windows.Add(new UsageWindow(
                id: "five_hour",
                label: "5h",
                usedPercent: fiveHourPercent,
                leftPercent: 100 - fiveHourPercent,
                estimated: false
            ));

            _snapshot.Windows.Add(new UsageWindow(
                id: "weekly",
                label: "week",
                usedPercent: weeklyPercent,
                leftPercent: 100 - weeklyPercent,
                estimated: false
            ));

            _snapshot.Confidence = ConfidenceLevel.High;
            _snapshot.LastRefresh = DateTime.UtcNow;
            _snapshot.Status = ProviderStatus.Ok;
        }
        catch (Exception ex)
        {
            _snapshot.Status = ProviderStatus.UnknownError;
            _snapshot.ErrorMessage = ex.Message;
        }
    }

    private List<string> GetLogFiles()
    {
        var files = new List<string>();
        var homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var claudeDir = Path.Combine(homeDir, ".claude", "projects");

        if (!Directory.Exists(claudeDir))
            return files;

        // Find all .jsonl files in subdirectories
        try
        {
            var jsonlFiles = Directory.GetFiles(claudeDir, "*.jsonl", SearchOption.AllDirectories);
            files.AddRange(jsonlFiles);
        }
        catch
        {
            // Ignore access errors
        }

        return files;
    }
}
