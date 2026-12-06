using ZimLabs.TableCreator.Internal.Formatting;

namespace ZimLabs.TableCreator.Tests;

public sealed class CsvEscaperTests
{
    [Theory]
    [InlineData("abc", ",", false, "abc")]
    [InlineData("a,b", ",", false, "\"a,b\"")]
    [InlineData("a\"b", ",", false, "\"a\"\"b\"")]
    [InlineData("a\nb", ",", false, "\"a\nb\"")]
    [InlineData("abc", ",", true, "\"abc\"")]
    public void Escape_ReturnsExpectedValue(string value, string delimiter, bool forceQuotes, string expected)
    {
        var result = CsvEscaper.Escape(value, delimiter, forceQuotes);

        Assert.Equal(result, expected);
    }
}
