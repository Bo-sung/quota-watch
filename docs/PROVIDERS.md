# Provider Implementation Guide

## Overview

Each quota provider tracks usage for a specific CLI tool. All providers implement `IQuotaProvider`.

## Provider: Claude Code

### Authentication Detection

Detect in this order:
1. Check `ANTHROPIC_API_KEY` env var → ApiKey
2. Check `~/.claude/config.json` or similar → Subscription/SessionToken
3. Check `~/.claude/projects` directory → Subscription
4. Default → Unknown

### Usage Metrics

**5-hour window**: Last 5 hours of usage
- Source: Latest session from `~/.claude/projects/**/*.jsonl`
- Confidence: High (from official session tokens)

**Weekly window**: Last 7 days of usage
- Source: Aggregate from weekly usage data if available, else estimate from recent usage patterns
- Confidence: High if official data, Estimated otherwise

### Log Format

JSONL format in `~/.claude/projects/**/*.jsonl`:
```json
{"type": "usage", "timestamp": "2026-05-10T12:00:00Z", "tokens": 1000, "cost": 0.05}
```

### Implementation Steps

1. Scan `~/.claude/projects/**/*.jsonl` (glob pattern)
2. Parse JSONL, aggregate by time window
3. Calculate percentages against limits
4. Mark confidence based on data source

## Provider: Codex/OpenAI CLI

### Authentication Detection

Detect in this order:
1. Check `OPENAI_API_KEY` env var → ApiKey
2. Check `~/.openai` config directory → SessionToken
3. Default → Unknown

### Usage Metrics

**5-hour window**: Last 5 hours of API calls
- Source: Local CLI log files
- Confidence: Estimated (based on request counts, not official API)

**Weekly window**: Last 7 days of API calls
- Source: Local CLI log files
- Confidence: Estimated

### Log Format

Format varies by CLI tool, commonly:
```
2026-05-10T12:00:00Z | Request | model=gpt-4 | tokens=150
```

### Implementation Steps

1. Scan `~/.openai/**/*` or `~/.codex/**/*`
2. Parse log files for API requests
3. Estimate token usage based on request patterns
4. Calculate percentages with estimated limits
5. Mark confidence as "estimated"

## Provider: Gemini CLI

### Authentication Detection

Detect in this order:
1. Check `GEMINI_API_KEY` or `GOOGLE_API_KEY` env var → ApiKey
2. Check `~/.config/gcloud` or Google OAuth files → OAuth
3. Default → Unknown

### Usage Metrics

**Daily window**: Usage for current calendar day
- Source: Gemini API quota information or local logs
- Confidence: Estimated

**RPM (Requests Per Minute)**: Current RPM usage
- Source: Calculated from recent request logs
- Confidence: Estimated

**Note**: Gemini uses different metrics than Claude/Codex, so DO NOT try to convert to 5h/weekly format.

### Log Format

Gemini CLI logs typically stored in:
- `~/.config/google-cloud-sdk/**/*`
- `~/.gemini/**/*`

### Implementation Steps

1. Scan Gemini log locations
2. Parse for API request logs
3. Calculate daily usage from current day's logs
4. Calculate RPM from last 60 seconds of logs
5. Compare against limits
6. Mark confidence as "estimated"

## Common Implementation Pattern

### BaseQuotaProvider

```csharp
public abstract class BaseQuotaProvider : IQuotaProvider
{
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        if (_auth == null)
            _auth = await DetectAuthAsync(cancellationToken);

        _snapshot = new ProviderSnapshot(Id, DisplayName, _auth);
        await OnRefreshAsync(cancellationToken);
    }

    protected virtual Task OnRefreshAsync(CancellationToken cancellationToken)
    {
        // Override in derived class to populate _snapshot.Windows
        return Task.CompletedTask;
    }
}
```

### Example Implementation

```csharp
public class ClaudeProvider : BaseQuotaProvider
{
    public override string Id => "claude";
    public override string DisplayName => "Claude Code";

    public override async Task<AuthInfo> DetectAuthAsync(CancellationToken ct)
    {
        // 1. Check env vars
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
            return new AuthInfo(AuthMode.ApiKey);

        // 2. Check config files
        var claudeDir = Path.Combine(Environment.GetFolderPath(SpecialFolder.UserProfile), ".claude");
        if (Directory.Exists(claudeDir))
            return new AuthInfo(AuthMode.Subscription);

        return new AuthInfo(AuthMode.Unknown);
    }

    protected override async Task OnRefreshAsync(CancellationToken ct)
    {
        if (_snapshot == null) throw new InvalidOperationException();

        try
        {
            var logFiles = GlobLogs();
            var usage = AggregateUsage(logFiles);
            
            _snapshot.Windows.Add(new UsageWindow("five_hour", "5h", 
                usage.FiveHourPercent, 100 - usage.FiveHourPercent, false));
            
            _snapshot.Windows.Add(new UsageWindow("weekly", "week",
                usage.WeeklyPercent, 100 - usage.WeeklyPercent, false));

            _snapshot.Confidence = ConfidenceLevel.High;
            _snapshot.LastRefresh = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            _snapshot.Status = ProviderStatus.UnknownError;
            _snapshot.ErrorMessage = ex.Message;
        }
    }

    private List<string> GlobLogs()
    {
        var basePath = Path.Combine(Environment.GetFolderPath(SpecialFolder.UserProfile), ".claude", "projects");
        // Expand glob pattern and return matching files
        return Directory.GetFiles(basePath, "*.jsonl", SearchOption.AllDirectories).ToList();
    }

    private UsageData AggregateUsage(List<string> logFiles)
    {
        // Parse JSONL files, aggregate by time window
        // Return calculated percentages
    }
}
```

## Testing Providers

Mock sample logs in `samples/logs/`:
- `samples/logs/claude.jsonl` - Claude Code sample logs
- `samples/logs/codex.jsonl` - Codex sample logs
- `samples/logs/gemini.jsonl` - Gemini sample logs

Tests should:
1. Parse sample logs correctly
2. Calculate expected percentages
3. Mark confidence appropriately
4. Handle missing/corrupted logs gracefully

## Error Handling

Providers must:
1. Not throw unhandled exceptions
2. Catch errors and set `Status` appropriately
3. Provide useful error messages
4. Continue trying other sources if one fails
5. Return partially complete data when possible

Example:
```csharp
try
{
    // Parse logs
}
catch (IOException ex)
{
    _snapshot.Status = ProviderStatus.NoData;
    _snapshot.ErrorMessage = $"Could not read log files: {ex.Message}";
}
```

## Limits and Quotas

### Claude Code (Subscription)
- 5-hour: 100% = full allocation for period
- Weekly: 100% = full allocation for week

### Codex/OpenAI (API Key)
- 5-hour: Based on account tier limits
- Weekly: Based on account tier limits

### Gemini
- Daily: Typically 60 requests/day or 1,000 requests/day depending on tier
- RPM: Typically 15-60 requests/minute

Limits should be:
- Auto-detected if possible from API
- Configurable in `config.json`
- Used to calculate percentages
