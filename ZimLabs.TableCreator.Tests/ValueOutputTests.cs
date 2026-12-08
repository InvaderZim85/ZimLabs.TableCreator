using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Lists;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class ValueOutputTests
{
    [Fact]
    public void CreateValueList_WithSingleObject_ReturnsValueList()
    {
        var item = CreateItem();

        var result = item.CreateValueList();

        Assert.Contains("ID", result);
        Assert.Contains("Name", result);
        Assert.Contains("Birthday", result);
        Assert.Contains("Max", result);
        Assert.Contains("2020-05-06", result);
    }

    [Fact]
    public void CreateValueList_WithIgnoredProperty_DoesNotRenderIgnoredProperty()
    {
        var item = CreateItem();

        var result = item.CreateValueList();

        Assert.DoesNotContain("IgnoredValue", result);
        Assert.DoesNotContain("Should not be rendered", result);
    }

    [Fact]
    public void CreateValueList_WithNumberedListType_ReturnsNumberedList()
    {
        var item = CreateItem();

        var result = item.CreateValueList(new TableCreatorListOptions
        {
            ListType = ListType.Numbers
        });

        Assert.Contains("1", result);
        Assert.Contains("ID", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateValueList_WithAlignPropertiesFalse_ReturnsValues()
    {
        var item = CreateItem();

        var result = item.CreateValueList(new TableCreatorListOptions
        {
            AlignProperties = false
        });

        Assert.Contains("ID", result);
        Assert.Contains("Name", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateValueTable_WithSingleObject_ReturnsTable()
    {
        var item = CreateItem();

        var result = item.CreateValueTable();

        Assert.Contains("+", result);
        Assert.Contains("|", result);
        Assert.Contains("Key", result);
        Assert.Contains("Value", result);
        Assert.Contains("ID", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateValueTable_WithMarkdownOutput_ReturnsMarkdownTable()
    {
        var item = CreateItem();

        var result = item.CreateValueTable(new TableCreatorOptions
        {
            OutputType = OutputType.Markdown
        });

        Assert.Contains("| Key ", result);
        Assert.Contains("| Value ", result);
        Assert.Contains("Max", result);
    }

    [Fact]
    public void CreateValueList_WithNullObject_ThrowsArgumentNullException()
    {
        TableTestItem? item = null;

        var exception = Assert.Throws<ArgumentNullException>(() => item!.CreateValueList());

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void CreateValueTable_WithNullObject_ThrowsArgumentNullException()
    {
        TableTestItem? item = null;

        var exception = Assert.Throws<ArgumentNullException>(() => item!.CreateValueTable());

        Assert.Equal("value", exception.ParamName);
    }

    private static TableTestItem CreateItem()
    {
        return new TableTestItem
        {
            Id = 1,
            Name = "Max",
            Birthday = new DateTime(2020, 5, 6)
        };
    }
}
