using System.Text.Json;

namespace QuotaWatch.Cli.Commands;

public class ConfigCommand
{
    public static int ExecutePath()
    {
        var configPath = GetConfigPath();
        Console.WriteLine(configPath);
        return 0;
    }

    public static int ExecuteInit()
    {
        var configPath = GetConfigPath();
        var configDir = Path.GetDirectoryName(configPath);

        if (configDir != null && !Directory.Exists(configDir))
        {
            Directory.CreateDirectory(configDir);
            Console.WriteLine($"Created config directory: {configDir}");
        }

        if (File.Exists(configPath))
        {
            Console.WriteLine($"Config file already exists: {configPath}");
            return 0;
        }

        var defaultConfig = new
        {
            providers = new
            {
                claude = new
                {
                    enabled = true,
                    log_paths = new[] { "~/.claude/projects/**/*.jsonl" },
                    limits = new { five_hour = "auto", weekly = "auto" }
                },
                codex = new
                {
                    enabled = true,
                    log_paths = new[] { "~/.codex/**/*.jsonl" },
                    limits = new { five_hour = "auto", weekly = "auto" }
                },
                gemini = new
                {
                    enabled = true,
                    daily_limit = 1000,
                    rpm_limit = 60,
                    log_paths = new[] { "~/.gemini/**/*", "~/.config/gemini/**/*" }
                }
            },
            refresh = new
            {
                default_interval_seconds = 60,
                use_file_watcher = true
            },
            output = new
            {
                show_auth = true,
                show_confidence = true,
                show_last_refresh = true
            }
        };

        var json = JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = true
        });

        File.WriteAllText(configPath, json);
        Console.WriteLine($"Created config file: {configPath}");
        return 0;
    }

    private static string GetConfigPath()
    {
        return Environment.OSVersion.Platform switch
        {
            PlatformID.Win32NT => Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "quota-watch",
                "config.json"
            ),
            PlatformID.Unix => Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".config",
                "quota-watch",
                "config.json"
            ),
            _ => Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".config",
                "quota-watch",
                "config.json"
            )
        };
    }
}
