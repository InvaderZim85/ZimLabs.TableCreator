using ZimLabs.TableCreator.Internal.Formatting;

namespace ZimLabs.TableCreator.Tests;

public sealed class DelimitedTextEscaperTests
{
    [Theory]
    [InlineData("abc", ",", false, "abc")]
    [InlineData("a,b", ",", false, "\"a,b\"")]
    [InlineData("a;b", ";", false, "\"a;b\"")]
    [InlineData("a\"b", ",", false, "\"a\"\"b\"")]
    [InlineData("a\nb", ",", false, "\"a\nb\"")]
    [InlineData("a\r\nb", ",", false, "\"a\r\nb\"")]
    [InlineData("abc", ",", true, "\"abc\"")]
    public void Escape_ReturnsExpectedValue(
        string value,
        string delimiter,
        bool forceQuotes,
        string expected)
    {
        var result = DelimitedTextEscaper.Escape(value, delimiter, forceQuotes);

        Assert.Equal(expected, result);
    }
}