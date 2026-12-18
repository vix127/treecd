using TreeCD.FileSystem;
using TreeCD.Input;
using Xunit;

namespace TreeCD.Tests;

public class TreeBrowserTests
{
    [Fact]
    public void EnterSelectsTheFirstEntry()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));

        var (_, selected) = Browse(fileSystem, Key(ConsoleKey.Enter));

        Assert.Equal(Path.Combine(TestPaths.Root, "alpha"), selected);
    }

    [Fact]
    public void DownAndEnterSelectsTheSecondEntry()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "beta"));

        var (_, selected) = Browse(fileSystem, Key(ConsoleKey.DownArrow), Key(ConsoleKey.Enter));

        Assert.Equal(Path.Combine(TestPaths.Root, "beta"), selected);
    }

    [Fact]
    public void EscapeCancelsWithoutSelecting()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));

        var (_, selected) = Browse(fileSystem, Key(ConsoleKey.Escape));

        Assert.Null(selected);
    }

    [Fact]
    public void RightArrowExpandsTheSelectedDirectory()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha", "beta"));

        var (output, _) = Browse(fileSystem, Key(ConsoleKey.RightArrow));

        Assert.Contains("beta", output);
    }

    [Fact]
    public void LeftArrowCollapsesTheSelectedDirectory()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha", "beta"));

        var (output, _) = Browse(fileSystem, Key(ConsoleKey.RightArrow), Key(ConsoleKey.LeftArrow));

        // The nested entry was rendered by the expanded frame, and the frame
        // after the collapse shows the directory collapsed again.
        Assert.Contains("▾ alpha", output);
        Assert.Contains("▸ alpha", output);
    }

    [Fact]
    public void RedirectedInputCancelsWithoutRendering()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));

        var writer = new StringWriter();
        var console = TestConsole.Create(writer);

        var selected = TreeBrowser.Browse(
            TestPaths.Root,
            fileSystem,
            console,
            new RedirectedInput(new ScriptedConsoleInput(Key(ConsoleKey.Enter))));

        Assert.Null(selected);
        Assert.Empty(writer.ToString());
    }

    private static (string Output, string? Selected) Browse(IFileSystem fileSystem, params ConsoleKeyInfo[] keys)
    {
        var writer = new StringWriter();
        var console = TestConsole.Create(writer);

        var selected = TreeBrowser.Browse(TestPaths.Root, fileSystem, console, new ScriptedConsoleInput(keys));

        return (writer.ToString(), selected);
    }

    private static ConsoleKeyInfo Key(ConsoleKey key) =>
        new('\0', key, shift: false, alt: false, control: false);

    private sealed class RedirectedInput(IConsoleInput inner) : IConsoleInput
    {
        public bool IsInputRedirected => true;

        public ConsoleKeyInfo ReadKey() => inner.ReadKey();
    }
}
