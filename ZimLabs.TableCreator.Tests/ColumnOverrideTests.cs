using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class ColumnOverrideTests
{
    [Fact]
    public void ColumnOverride_Default()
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
    
    [Fact]
    public void ColumnOverride_IgnoreColumn()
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

        var overrides = new List<ColumnOverride>
        {
            ColumnOverride.IgnoreColumn("Name")
        };

        var options = TableCreatorOptions
            .ForMarkdown()
            .WithOverrides(overrides)
            .Build();
        
        var result = items.CreateTable(options);

        Assert.DoesNotContain("Name", result);
        Assert.DoesNotContain("IgnoredValue", result);
        Assert.DoesNotContain("Do not show", result);
    }
    
    [Fact]
    public void ColumnOverride_ConfigureColumn()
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

        var overrides = new List<ColumnOverride>
        {
            ColumnOverride.Configure("Name", new ColumnAppearance("Firstname")),
            ColumnOverride.Configure("Birthday", new ColumnAppearance("Date of birth", "yyyy-MM-dd"))
        };

        var options = TableCreatorOptions
            .ForMarkdown()
            .WithOverrides(overrides)
            .Build();
        
        var result = items.CreateTable(options);

        Assert.DoesNotContain("Name", result);
        Assert.Contains("Date of birth", result);
        Assert.Contains("2020-05-06", result);
        Assert.DoesNotContain("IgnoredValue", result);
        Assert.DoesNotContain("Do not show", result);
    }
}