using Spectre.Console;

namespace TreeCD.Tests;

/// <summary>
/// Creates consoles that write plain text into a buffer instead of a terminal.
/// </summary>
internal static class TestConsole
{
    public static IAnsiConsole Create(TextWriter writer) => AnsiConsole.Create(new AnsiConsoleSettings
    {
        Out = new AnsiConsoleOutput(writer),
        Ansi = AnsiSupport.No,
        ColorSystem = ColorSystemSupport.NoColors
    });
}
