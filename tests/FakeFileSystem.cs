using TreeCD.FileSystem;

namespace TreeCD.Tests;

/// <summary>
/// An in-memory <see cref="IFileSystem"/> used to drive the navigator and the
/// renderer without touching the real file system.
/// </summary>
internal sealed class FakeFileSystem : IFileSystem
{
    private static readonly StringComparer Comparer = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;

    private readonly Dictionary<string, List<FileSystemEntry>> _children = new(Comparer);
    private readonly Dictionary<string, Exception> _failures = new(Comparer);

    /// <summary>Adds a directory, creating an empty listing for it.</summary>
    public FakeFileSystem AddDirectory(string path)
    {
        var full = Normalize(path);
        AddTo(ParentOf(full), full, isDirectory: true, isReparsePoint: false);
        _children.TryAdd(full, []);

        return this;
    }

    /// <summary>Adds a symbolic link to a directory.</summary>
    public FakeFileSystem AddReparsePoint(string path)
    {
        var full = Normalize(path);
        AddTo(ParentOf(full), full, isDirectory: true, isReparsePoint: true);
        _children.TryAdd(full, []);

        return this;
    }

    /// <summary>Adds a file below its parent directory.</summary>
    public FakeFileSystem AddFile(string path)
    {
        var full = Normalize(path);
        AddTo(ParentOf(full), full, isDirectory: false, isReparsePoint: false);

        return this;
    }

    /// <summary>
    /// Makes the directory fail with <paramref name="exception"/> when it is enumerated.
    /// </summary>
    public FakeFileSystem FailWith(string path, Exception exception)
    {
        _failures[Normalize(path)] = exception;

        return this;
    }

    public IReadOnlyList<FileSystemEntry> GetChildren(string directoryPath)
    {
        var full = Normalize(directoryPath);

        if (_failures.TryGetValue(full, out var failure))
        {
            throw failure;
        }

        if (_children.TryGetValue(full, out var entries))
        {
            return entries;
        }

        return [];
    }

    private void AddTo(string parentPath, string fullPath, bool isDirectory, bool isReparsePoint)
    {
        if (!_children.TryGetValue(parentPath, out var siblings))
        {
            siblings = [];
            _children[parentPath] = siblings;
        }

        siblings.Add(new FileSystemEntry(fullPath, isDirectory, isReparsePoint));
    }

    private static string ParentOf(string fullPath)
    {
        var parent = Path.GetDirectoryName(fullPath);

        return string.IsNullOrEmpty(parent) ? fullPath : Normalize(parent);
    }

    private static string Normalize(string path) =>
        Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
}
