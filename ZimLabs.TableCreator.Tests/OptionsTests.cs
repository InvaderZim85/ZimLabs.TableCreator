using System.Text;

using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Options.Lists;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Tests;

public sealed class OptionsTests
{
    [Fact]
    public void TableCreatorOptions_DefaultValues_AreExpected()
    {
        var options = new TableCreatorOptions();

        Assert.Equal(OutputType.Default, options.OutputType);
        Assert.False(options.PrintRowNumbers);
        Assert.True(options.IncludeCsvHeader);
        Assert.Equal(";", options.Delimiter);
        Assert.True(options.AlwaysQuoteCsvText);
        Assert.Equal(Encoding.UTF8, options.Encoding);
        Assert.Empty(options.Overrides);
    }

    [Fact]
    public void TableCreatorOptions_Default_ReturnsDefaultInstance()
    {
        var options = TableCreatorOptions.Default;

        Assert.Equal(OutputType.Default, options.OutputType);
    }

    [Fact]
    public void TableCreatorListOptions_Markdown_ReturnsMarkdownInstance()
    {
        var options = TableCreatorOptions.Markdown;

        Assert.Equal(OutputType.Markdown, options.OutputType);
    }

    [Fact]
    public void TableCreatorListOptions_Csv_ReturnsCsvInstance()
    {
        var options = TableCreatorOptions.Csv;

        Assert.Equal(OutputType.Csv, options.OutputType);
        Assert.True(options.IncludeCsvHeader);
        Assert.Equal(";", options.Delimiter);
    }

    [Fact]
    public void TableCreatorListOptions_DefaultValues_AreExpected()
    {
        var options = new TableCreatorListOptions();

        Assert.Equal(ListType.Bullets, options.ListType);
        Assert.True(options.AlignProperties);
        Assert.Equal(Encoding.UTF8, options.Encoding);
        Assert.Empty(options.Overrides);
    }

    [Fact]
    public void TableCreatorListOptions_Default_ReturnsDefaultInstance()
    {
        var options = TableCreatorListOptions.Bullets;

        Assert.Equal(ListType.Bullets, options.ListType);
        Assert.True(options.AlignProperties);
    }
}