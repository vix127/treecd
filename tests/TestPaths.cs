namespace TreeCD.Tests;

/// <summary>
/// Absolute paths shared by the tests.
/// </summary>
internal static class TestPaths
{
    /// <summary>
    /// A stable, absolute directory path. It does not have to exist on disk:
    /// the in-memory <see cref="FakeFileSystem"/> never touches the real file system.
    /// </summary>
    public static string Root { get; } = Path.Combine(Path.GetTempPath(), "treecd-tests", "root");
}
