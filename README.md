# quota-watch

Track Claude Code, Codex/OpenAI CLI, and Gemini CLI quota usage locally on Windows, macOS, and Linux.

## Features

- **Cross-platform**: Windows, macOS, Linux support
- **Lightweight**: Local log-based tracking, no heavy dependencies
- **Multiple formats**: Text and JSON output
- **Real-time monitoring**: Watch mode with configurable intervals
- **Provider detection**: Auto-detect authentication method (API Key, OAuth, Subscription, Session Token)
- **Confidence levels**: Clearly mark estimated vs. high-confidence data

## Installation

```bash
# Build from source
git clone https://github.com/yourusername/quota-watch.git
cd quota-watch
dotnet build -c Release
dotnet publish -c Release -o ./dist src/QuotaWatch.Cli
```

Add `./dist` to your PATH or run directly:
```bash
./dist/QuotaWatch.Cli
```

## Usage

### Show current quota status
```bash
quota-watch
quota-watch --json
```

### Refresh quota data
```bash
quota-watch refresh                    # All providers
quota-watch refresh claude             # Specific provider
quota-watch refresh codex
quota-watch refresh gemini
```

### Watch real-time
```bash
quota-watch watch                      # All providers
quota-watch watch claude               # Specific provider
quota-watch watch --interval 30        # Custom interval (seconds)
```

### Config management
```bash
quota-watch config path                # Show config file location
quota-watch config init                # Create default config
```

## Output Format

### Text Output
```
Claude Code
  auth        Subscription
  5h          72% used / 28% left
  week        41% used / 59% left
  confidence  high
  refresh     13s ago

Codex CLI
  auth        API Key
  5h          53% used / 47% left
  week        81% used / 19% left
  confidence  estimated
```

### JSON Output
```json
{
  "generated_at": "2026-05-10T12:00:00Z",
  "providers": [
    {
      "id": "claude",
      "name": "Claude Code",
      "auth": "Subscription",
      "confidence": "High",
      "windows": [
        {
          "id": "five_hour",
          "label": "5h",
          "used_percent": 72,
          "left_percent": 28,
          "estimated": false
        }
      ]
    }
  ]
}
```

## Configuration

Config file locations:
- **Windows**: `%APPDATA%/quota-watch/config.json`
- **macOS**: `~/Library/Application Support/quota-watch/config.json`
- **Linux**: `~/.config/quota-watch/config.json`

Default config:
```json
{
  "providers": {
    "claude": {
      "enabled": true,
      "log_paths": ["~/.claude/projects/**/*.jsonl"],
      "limits": {
        "five_hour": "auto",
        "weekly": "auto"
      }
    },
    "codex": {
      "enabled": true,
      "log_paths": ["~/.codex/**/*.jsonl"],
      "limits": {
        "five_hour": "auto",
        "weekly": "auto"
      }
    },
    "gemini": {
      "enabled": true,
      "daily_limit": 1000,
      "rpm_limit": 60,
      "log_paths": ["~/.gemini/**/*", "~/.config/gemini/**/*"]
    }
  },
  "refresh": {
    "default_interval_seconds": 60,
    "use_file_watcher": true
  },
  "output": {
    "show_auth": true,
    "show_confidence": true,
    "show_last_refresh": true
  }
}
```

## Architecture

- **QuotaWatch.Core**: Core interfaces and models
  - `IQuotaProvider`: Provider interface
  - Models: AuthInfo, ProviderSnapshot, QuotaWatchSnapshot
  
- **QuotaWatch.Cli**: CLI application
  - Commands: Show, Refresh, Watch, Config
  - Output formatting (Text, JSON)

- **QuotaWatch.Tests**: Test suite

## Development

```bash
# Build
dotnet build

# Run tests
dotnet test

# Run CLI
dotnet run --project src/QuotaWatch.Cli -- --help
```

## Supported Providers

### Claude Code
- **Auth modes**: Subscription, API Key, Session Token
- **Metrics**: 5-hour usage, Weekly usage
- **Confidence**: High (from official session data)

### Codex/OpenAI CLI
- **Auth modes**: API Key, Session Token
- **Metrics**: 5-hour usage, Weekly usage
- **Confidence**: Estimated (from local log parsing)

### Gemini CLI
- **Auth modes**: Google OAuth, API Key
- **Metrics**: Daily usage, RPM usage
- **Confidence**: Estimated

## Future Plans

- Desktop app (Avalonia-based) wrapping the Core library
- Real provider implementations (currently using Mock)
- Persistent cache system
- Webhook notifications
- Web dashboard

## License

MIT
