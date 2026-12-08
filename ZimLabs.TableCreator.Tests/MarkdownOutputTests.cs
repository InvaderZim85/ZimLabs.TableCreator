using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.Helpers;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class MarkdownOutputTests
{
    [Fact]
    public void CreateTable_WithMarkdownOutput_ReturnsMarkdownTable()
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

        var result = items.CreateTable(TableCreatorOptions.Markdown);

        Assert.Contains("| ID ", result);
        Assert.Contains("| Name ", result);
        Assert.Contains("| Birthday ", result);
        Assert.Contains("| Max ", result);
        Assert.Contains("| 2020-05-06 ", result);
    }

    [Fact]
    public void CreateTable_WithMarkdownOutput_IncludesSeparatorLine()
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

        var result = LineEndingHelper.Normalize(items.CreateTable(TableCreatorOptions.Markdown));

        Assert.Contains("---", result);
    }

    [Fact]
    public void CreateTable_WithMarkdownOutputAndIgnoredProperty_DoesNotRenderIgnoredProperty()
    {
        var items = new[]
        {
            new TableTestItem
            {
                Id = 1,
                Name = "Max",
                Birthday = new DateTime(2020, 5, 6),
                IgnoredValue = "Do not show"
            }
        };

        var result = items.CreateTable(TableCreatorOptions.Markdown);

        Assert.DoesNotContain("IgnoredValue", result);
        Assert.DoesNotContain("Do not show", result);
    }
}
