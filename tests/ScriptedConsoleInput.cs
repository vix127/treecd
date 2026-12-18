using TreeCD.Input;

namespace TreeCD.Tests;

/// <summary>
/// An <see cref="IConsoleInput"/> that replays a scripted sequence of key presses.
/// </summary>
internal sealed class ScriptedConsoleInput : IConsoleInput
{
    private readonly Queue<ConsoleKeyInfo> _keys;

    public ScriptedConsoleInput(params ConsoleKeyInfo[] keys) => _keys = new(keys);

    public bool IsInputRedirected => false;

    /// <summary>
    /// Returns the next scripted key press, or Escape once the script is exhausted.
    /// </summary>
    public ConsoleKeyInfo ReadKey() =>
        _keys.Count > 0
            ? _keys.Dequeue()
            : new ConsoleKeyInfo('\0', ConsoleKey.Escape, shift: false, alt: false, control: false);
}
