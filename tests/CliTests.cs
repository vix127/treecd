using Xunit;

namespace TreeCD.Tests;

public class CliTests
{
    [Fact]
    public void HelpIsWrittenToStdoutAndExitsZero()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Run(["--help"], output, error);

        Assert.Equal(0, exitCode);
        Assert.Contains("Usage: treecd", output.ToString());
        Assert.Empty(error.ToString());
    }

    [Fact]
    public void VersionIsWrittenToStdoutAndExitsZero()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Run(["--version"], output, error);

        Assert.Equal(0, exitCode);
        Assert.Contains("treecd", output.ToString());
        Assert.Empty(error.ToString());
    }

    [Fact]
    public void UnknownOptionIsReportedOnStderrAndExitsTwo()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Run(["--bogus"], output, error);

        Assert.Equal(2, exitCode);
        Assert.Empty(output.ToString());
        Assert.Contains("Unknown option 'bogus'.", error.ToString());
        Assert.Contains("--help", error.ToString());
    }

    [Fact]
    public void MissingDirectoryIsReportedOnStderrAndExitsTwo()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var missing = Path.Combine(TestPaths.Root, "no-such-directory");

        var exitCode = Program.Run([missing], output, error);

        Assert.Equal(2, exitCode);
        Assert.Empty(output.ToString());
        Assert.Contains("Directory does not exist", error.ToString());
    }

    [Fact]
    public void CancelledBrowseExitsOne()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var start = Directory.CreateTempSubdirectory("treecd-test");

        try
        {
            var exitCode = Program.Run([start.FullName], output, error, _ => null);

            Assert.Equal(1, exitCode);
            Assert.Empty(output.ToString());
            Assert.Empty(error.ToString());
        }
        finally
        {
            start.Delete(recursive: true);
        }
    }

    [Fact]
    public void SelectedDirectoryIsPrintedAndBecomesTheWorkingDirectory()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var start = Directory.CreateTempSubdirectory("treecd-test");
        var selected = Directory.CreateTempSubdirectory("treecd-test");
        var original = Directory.GetCurrentDirectory();

        try
        {
            var exitCode = Program.Run([start.FullName], output, error, _ => selected.FullName);

            Assert.Equal(0, exitCode);
            Assert.Equal(selected.FullName, output.ToString().Trim());
            Assert.Empty(error.ToString());

            // The current directory may be reported with symbolic links resolved
            // (macOS maps /var to /private/var), so compare the directories
            // themselves instead of their path strings.
            File.WriteAllText(Path.Combine(selected.FullName, "marker.txt"), "x");
            Assert.True(File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "marker.txt")));
        }
        finally
        {
            Directory.SetCurrentDirectory(original);
            start.Delete(recursive: true);
            selected.Delete(recursive: true);
        }
    }

    [Fact]
    public void FailingBrowseIsReportedOnStderrAndExitsTwo()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var start = Directory.CreateTempSubdirectory("treecd-test");

        try
        {
            var exitCode = Program.Run(
                [start.FullName],
                output,
                error,
                _ => throw new InvalidOperationException("boom"));

            Assert.Equal(2, exitCode);
            Assert.Empty(output.ToString());
            Assert.Contains("treecd failed: boom", error.ToString());
        }
        finally
        {
            start.Delete(recursive: true);
        }
    }
}
