using CommandLine;

namespace TreeCD.CommandLine;

/// <summary>
/// Turns command-line parser errors into messages that can be shown to users.
/// </summary>
public static class ErrorMessages
{
    /// <summary>Produces a human-readable description of a parse error.</summary>
    /// <param name="error">The error reported by the parser.</param>
    public static string Describe(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return error switch
        {
            UnknownOptionError unknown => $"Unknown option '{unknown.Token}'.",
            MissingValueOptionError missing => $"Option '{missing.NameInfo.NameText}' requires a value.",
            RepeatedOptionError repeated => $"Option '{repeated.NameInfo.NameText}' was specified more than once.",
            BadFormatConversionError bad => $"Invalid value for option '{bad.NameInfo.NameText}'.",
            _ => error.Tag.ToString(),
        };
    }
}
