using Spectre.Console;
using TreeCD.FileSystem;
using TreeCD.Navigation;
using TreeCD.Rendering;

namespace TreeCD.Input;

/// <summary>
/// Runs the interactive browse loop and returns the selected directory path.
/// </summary>
internal static class TreeBrowser
{
    /// <summary>
    /// Runs the interactive browse loop.
    /// </summary>
    /// <param name="startPath">The directory to start browsing from.</param>
    /// <param name="fileSystem">The file system to enumerate.</param>
    /// <param name="console">The console the tree is drawn on.</param>
    /// <param name="input">The source of key presses.</param>
    /// <returns>
    /// The selected directory, or <see langword="null"/> when the user cancels.
    /// </returns>
    public static string? Browse(
        string startPath,
        IFileSystem fileSystem,
        IAnsiConsole console,
        IConsoleInput? input = null)
    {
        ArgumentNullException.ThrowIfNull(startPath);
        ArgumentNullException.ThrowIfNull(fileSystem);
        ArgumentNullException.ThrowIfNull(console);

        input ??= new SystemConsoleInput();

        if (input.IsInputRedirected)
        {
            return null;
        }

        try
        {
            return RunLoop(startPath, fileSystem, console, input);
        }
        finally
        {
            TryClear(console);
            TryResetColor();
        }
    }

    private static string? RunLoop(
        string startPath,
        IFileSystem fileSystem,
        IAnsiConsole console,
        IConsoleInput input)
    {
        var navigator = new TreeNavigator(startPath, fileSystem);

        while (!navigator.IsCompleted && !navigator.IsCancelled)
        {
            try
            {
                TreeRenderer.Render(navigator, console);
            }
            catch
            {
                navigator.Cancel();
                break;
            }

            ConsoleKeyInfo key;
            try
            {
                key = input.ReadKey();
            }
            catch (InvalidOperationException)
            {
                navigator.Cancel();
                break;
            }

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    navigator.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    navigator.MoveDown();
                    break;
                case ConsoleKey.RightArrow:
                    navigator.ExpandSelected();
                    break;
                case ConsoleKey.LeftArrow:
                    navigator.CollapseSelected();
                    break;
                case ConsoleKey.Enter:
                    navigator.TryCompleteSelection();
                    break;
                case ConsoleKey.Escape:
                case ConsoleKey.Q:
                    navigator.Cancel();
                    break;
            }
        }

        return navigator.SelectedPath;
    }

    private static void TryClear(IAnsiConsole console)
    {
        try
        {
            console.Clear();
        }
        catch
        {
            // Ignore terminals that cannot be cleared.
        }
    }

    private static void TryResetColor()
    {
        try
        {
            System.Console.ResetColor();
        }
        catch
        {
            // Best effort only.
        }
    }
}
