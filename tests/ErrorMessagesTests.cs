using CommandLine;
using TreeCD.CommandLine;
using Xunit;

namespace TreeCD.Tests;

public class ErrorMessagesTests
{
    [Fact]
    public void UnknownOptionProducesHelpfulMessage()
    {
        var error = Assert.Single(ParseErrors("--bogus"));

        Assert.Equal("Unknown option 'bogus'.", ErrorMessages.Describe(error));
    }

    [Fact]
    public void UnknownShortOptionProducesHelpfulMessage()
    {
        var error = Assert.Single(ParseErrors("-x"));

        Assert.Equal("Unknown option 'x'.", ErrorMessages.Describe(error));
    }

    [Fact]
    public void RepeatedOptionProducesHelpfulMessage()
    {
        var error = Assert.Single(ParseErrors("--help", "--help"));

        Assert.Equal("Option 'h, help' was specified more than once.", ErrorMessages.Describe(error));
    }

    private static List<Error> ParseErrors(params string[] args)
    {
        var result = ParserFactory.Create().ParseArguments<Options>(args);

        return result.Errors.ToList();
    }
}
