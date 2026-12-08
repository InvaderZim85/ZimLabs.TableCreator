using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.Helpers;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class CsvOutputTests
{
    [Fact]
    public void CreateTable_WithCsvOutput_ReturnsCsvContent()
    {
        var items = new[]
        {
            new TableTestItem
            {
                Id = 1,
                Name = "Max",
                Birthday = new DateTime(2020, 5, 6)
            }
        };

        var options = TableCreatorOptions.Csv;
        
        var result = items.CreateTable(options);

        Assert.Contains("ID", result);
        Assert.Contains("Name", result);
        Assert.Contains("Birthday", result);
        Assert.Contains("Max", result);
        Assert.Contains("2020-05-06", result);
    }

    [Fact]
    public void CreateTable_WithCsvOutputAndDefaultDelimiter_UsesSemicolon()
    {
        var items = CreateSimpleCsvItems();

        var options = TableCreatorOptions
            .ForCsv()
            .QuoteTextOnlyWhenRequired()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("Name;Description", LineEndingHelper.Normalize(result));
        Assert.Contains("Max;Simple value", LineEndingHelper.Normalize(result));
    }

    [Fact]
    public void CreateTable_WithCsvOutputAndCustomDelimiter_UsesCustomDelimiter()
    {
        var items = CreateSimpleCsvItems();

        var options = TableCreatorOptions
            .ForCsv()
            .WithDelimiter(',')
            .QuoteTextOnlyWhenRequired()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("Name,Description", LineEndingHelper.Normalize(result));
        Assert.Contains("Max,Simple value", LineEndingHelper.Normalize(result));
    }

    [Fact]
    public void CreateTable_WithCsvOutputAndAddHeaderFalse_OmitsHeaderLine()
    {
        var items = CreateSimpleCsvItems();

        var options = TableCreatorOptions
            .ForCsv()
            .WithoutHeader()
            .QuoteTextOnlyWhenRequired()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.DoesNotContain("Name;Description", LineEndingHelper.Normalize(result));
        Assert.Contains("Max;Simple value", LineEndingHelper.Normalize(result));
    }

    [Fact]
    public void CreateTable_WithCsvValueContainingDelimiter_QuotesValue()
    {
        var items = new[]
        {
            new CsvTestItem
            {
                Name = "Max",
                Description = "Value with; delimiter"
            }
        };

        var options = TableCreatorOptions
            .ForCsv()
            .WithDelimiter(';')
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("\"Value with; delimiter\"", result);
    }

    [Fact]
    public void CreateTable_WithCsvValueContainingQuotes_EscapesQuotes()
    {
        var items = new[]
        {
            new CsvTestItem
            {
                Name = "Max",
                Description = "He said \"Hello\""
            }
        };

        var result = items.CreateTable(TableCreatorOptions.Csv);

        Assert.Contains("\"He said \"\"Hello\"\"\"", result);
    }

    [Fact]
    public void CreateTable_WithCsvValueContainingLineBreak_QuotesValue()
    {
        var items = new[]
        {
            new CsvTestItem
            {
                Name = "Max",
                Description = "Line 1\nLine 2"
            }
        };

        var result = items.CreateTable(TableCreatorOptions.Csv);

        Assert.Contains("\"Line 1\nLine 2\"", LineEndingHelper.Normalize(result));
    }

    [Fact]
    public void CreateTable_WithCsvOutputAndEncapsulateText_QuotesTextValues()
    {
        var items = CreateSimpleCsvItems();

        var options = TableCreatorOptions
            .ForCsv()
            .AlwaysQuoteText()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("\"Max\";\"Simple value\"", LineEndingHelper.Normalize(result));
    }

    [Fact]
    public void CreateTable_WithCsvOutputAndPrintLineNumbers_AddsLineNumberColumn()
    {
        var items = CreateSimpleCsvItems();

        var options = TableCreatorOptions
            .ForCsv()
            .WithRowNumbers()
            .QuoteTextOnlyWhenRequired()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("#;Name;Description", LineEndingHelper.Normalize(result));
        Assert.Contains("1;Max;Simple value", LineEndingHelper.Normalize(result));
    }

    private static CsvTestItem[] CreateSimpleCsvItems()
    {
        return
        [
            new CsvTestItem
            {
                Name = "Max",
                Description = "Simple value"
            }
        ];
    }
}
