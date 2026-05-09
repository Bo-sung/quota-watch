# quota-watch Architecture

## Overview

quota-watch is designed with a clear separation of concerns:

1. **Core** (`QuotaWatch.Core`): Provider-agnostic logic
2. **CLI** (`QuotaWatch.Cli`): Command-line interface
3. **Desktop** (future): Avalonia wrapper around Core

## Core Layer

### IQuotaProvider Interface

All quota providers implement `IQuotaProvider`:

```csharp
public interface IQuotaProvider
{
    string Id { get; }
    string DisplayName { get; }
    Task<AuthInfo> DetectAuthAsync(CancellationToken cancellationToken = default);
    Task RefreshAsync(CancellationToken cancellationToken = default);
    Task<ProviderSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
```

**Methods**:
- `DetectAuthAsync()`: Detect how the user is authenticated
- `RefreshAsync()`: Refresh quota data from logs/config
- `GetSnapshotAsync()`: Get current quota status

### Models

**AuthInfo**: Authentication details
- `Mode`: enum (Unknown, ApiKey, OAuth, Subscription, SessionToken)
- `DetectedAt`: timestamp of detection

**ProviderSnapshot**: Current state of a provider
- `Id`, `DisplayName`: Provider identity
- `Auth`: Authentication info
- `Confidence`: Data confidence level
- `LastRefresh`: Last refresh timestamp
- `Status`: Provider status
- `Windows`: List of usage windows
- `ErrorMessage`: Error details if applicable

**UsageWindow**: A time window with usage data
- `Id`: Unique identifier (five_hour, weekly, daily, rpm, etc.)
- `Label`: Display label
- `UsedPercent`, `LeftPercent`: Usage percentages
- `Estimated`: Whether this is an estimated value

**ConfidenceLevel**: enum
- `Unknown`: No data
- `Low`: Unreliable data
- `Estimated`: Reasonable estimate
- `High`: Official/accurate data

**ProviderStatus**: enum
- `Ok`: Data available
- `NoData`: No log data found
- `ConfigError`: Config error
- `UnknownError`: Unexpected error

### Design Decisions

1. **Error Resilience**: One provider failure doesn't block others
2. **Async/await**: All I/O is asynchronous
3. **CancellationToken**: All async methods support cancellation
4. **Minimal Dependencies**: Only System.Text.Json, no external packages
5. **Confidence Transparency**: Always indicate data quality

## CLI Layer

### Command Structure

```
quota-watch [command] [options]

Commands:
  (default)  Show current status
  refresh    Refresh quota data
  watch      Monitor in real-time
  config     Manage configuration
```

### Commands

#### Show (default)
- Text output with formatted tables
- Optional `--json` for JSON output
- No provider refresh, uses cached data

#### Refresh
- `refresh` - all providers
- `refresh <provider>` - specific provider
- Scans logs, updates cache
- Outputs status messages

#### Watch
- Continuous monitoring with interval
- Real-time updates with clear refresh
- Ctrl+C to exit
- `--interval` to customize timing (default 60s)

#### Config
- `config path` - show config file location
- `config init` - create default config

### Output Formatting

#### Text Format
- Provider name + metadata (auth, confidence, refresh time)
- One line per usage window
- Human-readable time deltas

#### JSON Format
- Structured data with snake_case properties
- Enum values as strings
- ISO 8601 timestamps
- Suitable for parsing and integration

## Provider Implementation

### BaseQuotaProvider

Provides common functionality:
- Auth detection caching
- Snapshot caching
- Refresh orchestration

Derived classes override:
- `DetectAuthAsync()` for auth detection
- `OnRefreshAsync()` for data collection

### Mock Providers (Current)

- `MockClaudeProvider`: Subscription auth, high confidence
- `MockCodexProvider`: API Key auth, estimated confidence
- `MockGeminiProvider`: OAuth auth, estimated confidence

### Real Providers (Future)

Will parse actual logs:
- Claude: `~/.claude/projects/**/*.jsonl`
- Codex: `~/.codex/**/*.jsonl`
- Gemini: `~/.gemini/**/*`, `~/.config/gemini/**/*`

## Data Flow

```
User Input
    ↓
CLI Handler (Program.cs)
    ↓
Command (Show/Refresh/Watch)
    ↓
ProviderRegistry
    ↓
IQuotaProvider implementations
    ↓
Output Formatter (Text/JSON)
    ↓
Console Output
```

## Configuration

Default paths:
- Windows: `%APPDATA%/quota-watch/config.json`
- macOS: `~/Library/Application Support/quota-watch/config.json`
- Linux: `~/.config/quota-watch/config.json`

Loaded and validated by CLI, passed to providers as needed.

## Testing Strategy

1. **Unit Tests**: Models, formatting functions
2. **Integration Tests**: Provider interfaces with mock data
3. **Command Tests**: CLI argument parsing and output

## Future Extensibility

### Desktop Application

Avalonia-based wrapper:
- References QuotaWatch.Core
- Provides UI for configuration
- Real-time monitoring dashboard
- System tray integration

### Plugin System

Could support custom providers via:
- Provider factory pattern
- Configuration-driven registration

### Cloud Integration

Could add:
- Remote config storage
- Historical tracking
- Cross-device sync
