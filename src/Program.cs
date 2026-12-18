using CommandLine;
using Spectre.Console;
using TreeCD.CommandLine;
using TreeCD.FileSystem;
using TreeCD.Input;

namespace TreeCD;

public static class Program
{
    /// <summary>Exit code used when the user cancels the browser.</summary>
    internal const int ExitCancelled = 1;

    /// <summary>Exit code used for usage errors and runtime failures.</summary>
    internal const int ExitError = 2;

    public static int Main(string[] args)
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);

        return Run(args, System.Console.Out, System.Console.Error);
    }

    /// <summary>
    /// Runs <c>treecd</c> and returns the exit code instead of terminating the process.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="output">Receives the selected directory on success.</param>
    /// <param name="error">Receives diagnostics.</param>
    /// <param name="browse">
    /// Runs the interactive browser over a directory and returns the selected path,
    /// or <see langword="null"/> when the user cancels. Defaults to the real browser.
    /// </param>
    internal static int Run(
        string[] args,
        TextWriter output,
        TextWriter error,
        Func<string, string?>? browse = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        browse ??= static path => TreeBrowser.Browse(
            path,
            new PhysicalFileSystem(),
            CreateBrowserConsole(),
            new SystemConsoleInput());

        return ParserFactory.Create().ParseArguments<Options>(args).MapResult(
            options => Execute(options, output, error, browse),
            parseErrors => ReportErrors(parseErrors, error));
    }

    private static int Execute(
        Options options,
        TextWriter output,
        TextWriter error,
        Func<string, string?> browse)
    {
        if (options.Help)
        {
            output.WriteLine(HelpText);
            return 0;
        }

        if (options.Version)
        {
            output.WriteLine(VersionText());
            return 0;
        }

        var startPath = options.StartPath ?? Directory.GetCurrentDirectory();

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(startPath);
        }
        catch (Exception ex)
        {
            error.WriteLine($"Invalid path: {ex.Message}");
            return ExitError;
        }

        if (!Directory.Exists(fullPath))
        {
            error.WriteLine($"Directory does not exist: {fullPath}");
            return ExitError;
        }

        string? selectedPath;
        try
        {
            selectedPath = browse(fullPath);
        }
        catch (Exception ex)
        {
            error.WriteLine($"treecd failed: {ex.Message}");
            return ExitError;
        }

        if (selectedPath is null)
        {
            return ExitCancelled;
        }

        try
        {
            Directory.SetCurrentDirectory(selectedPath);
            Environment.CurrentDirectory = selectedPath;
        }
        catch (Exception ex)
        {
            error.WriteLine($"Could not change directory: {ex.Message}");
            return ExitError;
        }

        output.WriteLine(selectedPath);
        return 0;
    }

    private static int ReportErrors(IEnumerable<Error> errors, TextWriter error)
    {
        foreach (var parseError in errors)
        {
            error.WriteLine($"treecd: {ErrorMessages.Describe(parseError)}");
        }

        error.WriteLine("Try 'treecd --help' for more information.");
        return ExitError;
    }

    private static string VersionText()
    {
        var version = typeof(Program).Assembly.GetName().Version;

        return version is null ? "treecd" : $"treecd {version}";
    }

    private static IAnsiConsole CreateBrowserConsole() => AnsiConsole.Create(
        new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(System.Console.Error)
        });

    private const string HelpText = """
        Usage: treecd [DIRECTORY]

        Browse DIRECTORY (or the current directory) as an expandable tree.

        Options:
          -h, --help       Show this help text.
          -v, --version    Show the version.

        Keys:
          Up/Down          Move the selection.
          Right            Expand a directory.
          Left             Collapse a directory.
          Enter            Select the highlighted directory and exit.
          Esc or Q         Cancel without changing directory.
        """;
}
