using System.Text.RegularExpressions;

namespace QuotaWatch.Core.Parsers;

public static class AnsiStripper
{
    private static readonly Regex AnsiPattern = new(
        @"\x1B\[([0-9;]*)[mGKHFJABCDsuhl]|\x1B[()][0-9A-Z]|\x1B[=>]|\r",
        RegexOptions.Compiled);

    public static string Strip(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;
        return AnsiPattern.Replace(input, string.Empty);
    }
}
