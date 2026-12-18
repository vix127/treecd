using TreeCD.FileSystem;
using TreeCD.Navigation;
using TreeCD.Rendering;
using Xunit;

namespace TreeCD.Tests;

public class TreeRendererTests
{
    [Fact]
    public void RendersTheNamesOfTheRootChildren()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.AddFile(Path.Combine(TestPaths.Root, "zeta.txt"));

        var output = Render(new TreeNavigator(TestPaths.Root, fileSystem));

        Assert.Contains("alpha", output);
        Assert.Contains("zeta.txt", output);
    }

    [Fact]
    public void RendersAnEmptyDirectoryMessage()
    {
        var output = Render(new TreeNavigator(TestPaths.Root, new FakeFileSystem()));

        Assert.Contains("(empty directory)", output);
    }

    [Fact]
    public void NestedDirectoriesAreIndented()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha", "beta"));

        var navigator = new TreeNavigator(TestPaths.Root, fileSystem);
        navigator.ExpandSelected();

        var output = Render(navigator);

        Assert.Contains("▾ alpha", output);
        Assert.Contains("  ▸ beta", output);
    }

    [Fact]
    public void OnlyTheEntriesThatFitIntoTheViewportAreRendered()
    {
        var fileSystem = new FakeFileSystem();
        for (var i = 0; i < 40; i++)
        {
            fileSystem.AddFile(Path.Combine(TestPaths.Root, $"file{i:D2}.txt"));
        }

        var output = Render(new TreeNavigator(TestPaths.Root, fileSystem), windowHeight: 10);

        Assert.Contains("file00.txt", output);
        Assert.DoesNotContain("file39.txt", output);
    }

    [Fact]
    public void TheRenderedTreeFitsIntoTheViewport()
    {
        var fileSystem = new FakeFileSystem();
        for (var i = 0; i < 40; i++)
        {
            fileSystem.AddFile(Path.Combine(TestPaths.Root, $"file{i:D2}.txt"));
        }

        const int windowHeight = 10;
        var output = Render(new TreeNavigator(TestPaths.Root, fileSystem), windowHeight);
        var lines = output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

        // Two header rows, seven entry rows, and one row left free at the bottom.
        Assert.Equal(windowHeight - 1, lines.Length);
    }

    [Fact]
    public void RendersARealDirectory()
    {
        var root = Directory.CreateTempSubdirectory("treecd-test");

        try
        {
            Directory.CreateDirectory(Path.Combine(root.FullName, "alpha"));
            File.WriteAllText(Path.Combine(root.FullName, "zeta.txt"), "x");

            var output = Render(new TreeNavigator(root.FullName, new PhysicalFileSystem()));

            Assert.Contains("alpha", output);
            Assert.Contains("zeta.txt", output);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public void UnreadableDirectoriesAreMarked()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddDirectory(Path.Combine(TestPaths.Root, "alpha"));
        fileSystem.FailWith(Path.Combine(TestPaths.Root, "alpha"), new IOException("nope"));

        var navigator = new TreeNavigator(TestPaths.Root, fileSystem);
        navigator.ExpandSelected();

        var output = Render(navigator);

        Assert.Contains("(unreadable)", output);
    }

    [Fact]
    public void TheStatusMessageIsRendered()
    {
        var fileSystem = new FakeFileSystem();
        fileSystem.AddReparsePoint(Path.Combine(TestPaths.Root, "link"));

        var navigator = new TreeNavigator(TestPaths.Root, fileSystem);
        navigator.ExpandSelected();

        var output = Render(navigator);

        Assert.Contains("Reparse points are not expanded", output);
    }

    [Theory]
    [InlineData(0, 0, 5, 0, 0)]
    [InlineData(3, 0, 5, 0, 3)]
    [InlineData(10, 0, 5, 0, 5)]
    [InlineData(10, 4, 5, 0, 5)]
    [InlineData(10, 5, 5, 3, 8)]
    [InlineData(10, 9, 5, 5, 10)]
    [InlineData(10, 9, 20, 0, 10)]
    public void ComputeVisibleRangeScrollsAroundTheSelection(
        int totalCount,
        int selectedIndex,
        int pageSize,
        int expectedStart,
        int expectedEnd)
    {
        var (start, end) = TreeRenderer.ComputeVisibleRange(totalCount, selectedIndex, pageSize);

        Assert.Equal(expectedStart, start);
        Assert.Equal(expectedEnd, end);
    }

    [Fact]
    public void ComputeVisibleRangeAlwaysContainsTheSelection()
    {
        const int totalCount = 25;

        for (var selectedIndex = 0; selectedIndex < totalCount; selectedIndex++)
        {
            var (start, end) = TreeRenderer.ComputeVisibleRange(totalCount, selectedIndex, 7);

            Assert.InRange(selectedIndex, start, end - 1);
        }
    }

    private static string Render(TreeNavigator navigator, int windowHeight = TreeRenderer.DefaultWindowHeight)
    {
        var writer = new StringWriter();
        var console = TestConsole.Create(writer);

        TreeRenderer.Render(navigator, console, windowHeight);

        return writer.ToString();
    }
}
