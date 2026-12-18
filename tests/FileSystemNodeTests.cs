using TreeCD.Tree;
using Xunit;

namespace TreeCD.Tests;

public class FileSystemNodeTests
{
    [Fact]
    public void NameFallsBackToFullPathForFilesystemRoot()
    {
        var root = Path.GetPathRoot(TestPaths.Root)!;
        var node = new FileSystemNode(root, isDirectory: true, isReparsePoint: false);

        Assert.False(string.IsNullOrEmpty(node.Name));
        Assert.Equal(node.FullPath, node.Name);
    }

    [Fact]
    public void NameIsTheLeafOfTheFullPath()
    {
        var node = new FileSystemNode(
            Path.Combine(TestPaths.Root, "alpha", "beta"),
            isDirectory: true,
            isReparsePoint: false);

        Assert.Equal("beta", node.Name);
    }
}
