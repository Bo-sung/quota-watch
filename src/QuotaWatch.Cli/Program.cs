using QuotaWatch.Cli.Commands;

// Simple CLI argument handling
if (args.Length == 0)
{
    return await ShowCommand.ExecuteAsync(false);
}

var command = args[0];
var jsonOutput = args.Contains("--json");

var result = command switch
{
    "refresh" => await RefreshCommand.ExecuteAsync(GetProvider(args)),
    "watch" => await WatchCommand.ExecuteAsync(GetProvider(args), GetInterval(args)),
    "config" => HandleConfigCommand(args.Skip(1).ToArray()),
    "--json" => await ShowCommand.ExecuteAsync(true),
    "-j" => await ShowCommand.ExecuteAsync(true),
    "--help" or "-h" or "help" => PrintHelp(),
    "--version" or "-v" => PrintVersion(),
    _ => await ShowCommand.ExecuteAsync(jsonOutput)
};

return result;

static string? GetProvider(string[] args)
{
    if (args.Length > 1 && !args[1].StartsWith("--"))
        return args[1];
    return null;
}

static int GetInterval(string[] args)
{
    var intervalIdx = Array.FindIndex(args, x => x == "--interval" || x == "-i");
    if (intervalIdx >= 0 && intervalIdx < args.Length - 1)
    {
        if (int.TryParse(args[intervalIdx + 1], out var interval))
            return interval;
    }
    return 60;
}

static int HandleConfigCommand(string[] args)
{
    if (args.Length == 0)
    {
        PrintConfigHelp();
        return 0;
    }

    return args[0] switch
    {
        "path" => ConfigCommand.ExecutePath(),
        "init" => ConfigCommand.ExecuteInit(),
        _ => PrintConfigHelp()
    };
}

static int PrintHelp()
{
    Console.WriteLine("""
        quota-watch - Track Claude/OpenAI/Gemini CLI quota usage locally

        Usage:
          quota-watch                      Show current quota status
          quota-watch --json               Show in JSON format
          quota-watch refresh              Refresh all providers
          quota-watch refresh <provider>   Refresh specific provider (claude, codex, gemini)
          quota-watch watch                Watch quota in real-time
          quota-watch watch <provider>     Watch specific provider
          quota-watch watch --interval <sec>  Set watch interval (default: 60)
          quota-watch config path          Show config file path
          quota-watch config init          Initialize default config

        Options:
          --json, -j                       JSON output
          --interval, -i <seconds>         Watch interval
          --help, -h                       Show help
          --version, -v                    Show version
        """);
    return 0;
}

static int PrintConfigHelp()
{
    Console.WriteLine("""
        quota-watch config <command>

        Commands:
          path       Show config file location
          init       Create default config file
        """);
    return 0;
}

static int PrintVersion()
{
    Console.WriteLine("quota-watch 1.0.0");
    return 0;
}
