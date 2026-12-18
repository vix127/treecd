namespace TreeCD.Input;

/// <summary>
/// Reads key presses for the interactive browser.
/// </summary>
internal interface IConsoleInput
{
    /// <summary>
    /// Whether the input is redirected and therefore cannot be read interactively.
    /// </summary>
    bool IsInputRedirected { get; }

    /// <summary>
    /// Reads the next key press, waiting for it if necessary.
    /// </summary>
    ConsoleKeyInfo ReadKey();
}
