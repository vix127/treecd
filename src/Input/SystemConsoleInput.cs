namespace TreeCD.Input;

/// <summary>
/// Reads key presses from the console the process is attached to.
/// </summary>
internal sealed class SystemConsoleInput : IConsoleInput
{
    public bool IsInputRedirected => System.Console.IsInputRedirected;

    public ConsoleKeyInfo ReadKey() => System.Console.ReadKey(intercept: true);
}
