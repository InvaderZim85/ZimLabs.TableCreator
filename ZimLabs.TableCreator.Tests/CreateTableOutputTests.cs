using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.Helpers;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class CreateTableOutputTests
{
    [Fact]
    public void CreateTable_WithSimpleList_ReturnsAsciiTable()
    {
        var items = new[]
        {
            new TableTestItem
            {
                Id = 1,
                Name = "Max",
                Birthday = new DateTime(2000, 1, 2)
            },
            new TableTestItem
            {
                Id = 2,
                Name = "Erika",
                Birthday = new DateTime(2001, 3, 4)
            }
        };

        var result = items.CreateTable();

        Assert.Contains("+", result);
        Assert.Contains("|", result);
        Assert.Contains("ID", result);
        Assert.Contains("Name", result);
        Assert.Contains("Birthday", result);
        Assert.Contains("Max", result);
        Assert.Contains("Erika", result);
    }

    [Fact]
    public void CreateTable_WithAppearanceDisplayName_UsesCustomColumnNames()
    {
        var items = CreateSingleItem();

        var result = items.CreateTable();

        Assert.Contains("ID", result);
        Assert.Contains("Name", result);
        Assert.Contains("Birthday", result);
    }

    [Fact]
    public void CreateTable_WithIgnoredProperty_DoesNotRenderIgnoredProperty()
    {
        var items = CreateSingleItem();

        var result = items.CreateTable();

        Assert.DoesNotContain("IgnoredValue", result);
        Assert.DoesNotContain("Should not be rendered", result);
    }

    [Fact]
    public void CreateTable_WithDateFormat_UsesConfiguredDateFormat()
    {
        var items = CreateSingleItem();

        var result = items.CreateTable();

        Assert.Contains("2020-05-06", result);
        Assert.DoesNotContain("06.05.2020", result);
    }

    [Fact]
    public void CreateTable_WithAddHeaderFalse_DoesNotRenderHeader()
    {
        var items = CreateSingleItem();

        var options = TableCreatorOptions
            .ForCsv()
            .WithoutHeader()
            .Build();
        
        var result = items.CreateTable(options);

        Assert.DoesNotContain("ID", result);
        Assert.DoesNotContain("Birthday", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateTable_WithPrintLineNumbers_AddsLineNumberColumn()
    {
        var items = CreateSingleItem();

        var options = TableCreatorOptions
            .ForCsv()
            .WithRowNumbers("Row")
            .Build();
        
        var result = items.CreateTable(options);

        Assert.Contains("Row", result);
        Assert.Contains("1", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateTable_WithNullSource_ThrowsArgumentNullException()
    {
        IEnumerable<TableTestItem>? items = null;

        var exception = Assert.Throws<ArgumentNullException>(() => items!.CreateTable());

        Assert.Equal("source", exception.ParamName);
    }

    [Fact]
    public void CreateTable_WithKnownData_MatchesExpectedOutput()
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

        var result = items.CreateTable();

        const string expected = """
                                +----+------+------------+
                                | ID | Name | Birthday   |
                                +----+------+------------+
                                |  1 | Max  | 2020-05-06 |
                                +----+------+------------+

                                """;

        Assert.Equal(
            LineEndingHelper.Normalize(expected),
            LineEndingHelper.Normalize(result));
    }

    private static TableTestItem[] CreateSingleItem()
    {
        return
        [
            new TableTestItem
            {
                Id = 1,
                Name = "Max",
                Birthday = new DateTime(2020, 5, 6)
            }
        ];
    }
}
