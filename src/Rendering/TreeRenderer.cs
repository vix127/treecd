using Spectre.Console;
using TreeCD.Navigation;
using TreeCD.Tree;

namespace TreeCD.Rendering;

/// <summary>
/// Renders the current navigation state to the console.
/// </summary>
public static class TreeRenderer
{
    /// <summary>The window height assumed when the real terminal size cannot be read.</summary>
    internal const int DefaultWindowHeight = 30;

    /// <summary>
    /// Renders the tree, sizing the viewport to the current terminal.
    /// </summary>
    /// <param name="navigator">The navigation state to render.</param>
    /// <param name="console">The console to draw on.</param>
    public static void Render(TreeNavigator navigator, IAnsiConsole console) =>
        Render(navigator, console, GetWindowHeight());

    /// <summary>
    /// Renders the tree into a viewport of the given height.
    /// </summary>
    /// <param name="navigator">The navigation state to render.</param>
    /// <param name="console">The console to draw on.</param>
    /// <param name="windowHeight">The number of terminal rows available.</param>
    internal static void Render(TreeNavigator navigator, IAnsiConsole console, int windowHeight)
    {
        ArgumentNullException.ThrowIfNull(navigator);
        ArgumentNullException.ThrowIfNull(console);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowHeight);

        try { console.Clear(); } catch { }

        console.MarkupLine($"[bold]treecd[/]  {Markup.Escape(navigator.Root.FullPath)}");
        console.MarkupLine("[grey]Up/Down move  Right expand  Left collapse  Enter select  Esc/Q quit[/]");

        var hasStatus = !string.IsNullOrEmpty(navigator.StatusMessage);
        if (hasStatus)
        {
            console.MarkupLine($"[yellow]{Markup.Escape(navigator.StatusMessage)}[/]");
        }

        var visible = navigator.VisibleNodes;
        if (visible.Count == 0)
        {
            console.MarkupLine("[grey](empty directory)[/]");
            return;
        }

        // The title and the key hints always take two rows; the status message
        // adds a third one when it is present. One further row is left free so
        // the tree never fills the terminal to its very last row.
        var headerLines = hasStatus ? 3 : 2;
        var pageSize = Math.Max(1, windowHeight - headerLines - 1);
        var (startIndex, endIndex) = ComputeVisibleRange(visible.Count, navigator.SelectedIndex, pageSize);

        for (var i = startIndex; i < endIndex; i++)
        {
            var node = visible[i];
            var depth = GetDepth(node, navigator.Root);
            var indent = new string(' ', depth * 2);
            var marker = node.IsDirectory
                ? node.IsExpanded ? "▾" : "▸"
                : " ";

            var name = Markup.Escape(node.Name);
            if (node.IsDirectory)
            {
                name = $"[blue]{name}[/]";
            }
            else
            {
                name = $"[grey]{name}[/]";
            }

            if (node.HasError)
            {
                name += " [red](unreadable)[/]";
            }

            var line = $"{indent}{marker} {name}";
            if (i == navigator.SelectedIndex)
            {
                // Highlight the selected row. The inner color of the entry wins,
                // so the row is distinguished by its background.
                console.MarkupLine($"[black on white]{line}[/]");
            }
            else
            {
                console.MarkupLine(line);
            }
        }
    }

    /// <summary>
    /// Computes the half-open range of entries that fit into the viewport while
    /// keeping the selected entry visible.
    /// </summary>
    /// <param name="totalCount">The total number of visible entries.</param>
    /// <param name="selectedIndex">The index of the selected entry.</param>
    /// <param name="pageSize">The number of rows available for entries.</param>
    /// <returns>The first index to render and the index just past the last one.</returns>
    internal static (int Start, int End) ComputeVisibleRange(int totalCount, int selectedIndex, int pageSize)
    {
        if (totalCount <= 0)
        {
            return (0, 0);
        }

        if (pageSize < 1)
        {
            pageSize = 1;
        }

        var start = 0;
        if (selectedIndex >= pageSize)
        {
            start = selectedIndex - (pageSize / 2);
        }

        start = Math.Clamp(start, 0, Math.Max(0, totalCount - pageSize));

        return (start, Math.Min(totalCount, start + pageSize));
    }

    private static int GetDepth(FileSystemNode node, FileSystemNode root)
    {
        var depth = 0;
        var current = node.Parent;
        while (current is not null && current != root)
        {
            depth++;
            current = current.Parent;
        }

        return depth;
    }

    private static int GetWindowHeight()
    {
        try
        {
            var height = System.Console.WindowHeight;

            return height > 0 ? height : DefaultWindowHeight;
        }
        catch
        {
            return DefaultWindowHeight;
        }
    }
}
