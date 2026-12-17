using CommandLine;

namespace TreeCD.CommandLine;

/// <summary>
/// Creates the command-line parser used by <c>treecd</c>.
/// </summary>
public static class ParserFactory
{
    /// <summary>
    /// Creates a parser with automatic help and version output disabled, so that
    /// <c>treecd</c> can render its own help text and version banner.
    /// </summary>
    public static Parser Create() => new(settings =>
    {
        settings.AutoHelp = false;
        settings.AutoVersion = false;
    });
}
