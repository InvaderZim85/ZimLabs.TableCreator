using System.Text;
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;
using ZimLabs.TableCreator.Tests.Helpers;
using ZimLabs.TableCreator.Tests.TestData;

namespace ZimLabs.TableCreator.Tests;

public sealed class SaveOutputTests
{
    [Fact]
    public void SaveTable_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var items = CreateItems();

            items.SaveTable(filePath);

            Assert.True(File.Exists(filePath));

            var content = File.ReadAllText(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Fact]
    public async Task SaveTableAsync_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var items = CreateItems();

            await items.SaveTableAsync(filePath);

            Assert.True(File.Exists(filePath));

            var content = await File.ReadAllTextAsync(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Fact]
    public void SaveValue_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var item = CreateItem();

            item.SaveValue(filePath);

            Assert.True(File.Exists(filePath));

            var content = File.ReadAllText(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Fact]
    public async Task SaveValueAsync_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var item = CreateItem();

            await item.SaveValueAsync(filePath);

            Assert.True(File.Exists(filePath));

            var content = await File.ReadAllTextAsync(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Fact]
    public void SaveValueAsTable_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var item = CreateItem();

            item.SaveValueAsTable(filePath);

            Assert.True(File.Exists(filePath));

            var content = File.ReadAllText(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Fact]
    public async Task SaveValueAsTableAsync_WithValidPath_CreatesFileWithContent()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var item = CreateItem();

            await item.SaveValueAsTableAsync(filePath);

            Assert.True(File.Exists(filePath));

            var content = await File.ReadAllTextAsync(filePath);

            Assert.False(string.IsNullOrWhiteSpace(content));
            Assert.Contains("Max", content);
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SaveTable_WithInvalidPath_ThrowsArgumentException(string filePath)
    {
        var items = CreateItems();

        Assert.Throws<ArgumentException>(() => items.SaveTable(filePath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SaveValue_WithInvalidPath_ThrowsArgumentException(string filePath)
    {
        var item = CreateItem();

        Assert.Throws<ArgumentException>(() => item.SaveValue(filePath));
    }

    [Fact]
    public void SaveTable_WithCustomEncoding_WritesFile()
    {
        var filePath = TempFileHelper.CreateTempFilePath();

        try
        {
            var items = CreateItems();

            items.SaveTable(filePath, new TableCreatorOptions
            {
                Encoding = Encoding.UTF8
            });

            Assert.True(File.Exists(filePath));
            Assert.Contains("Max", File.ReadAllText(filePath, Encoding.UTF8));
        }
        finally
        {
            TempFileHelper.DeleteIfExists(filePath);
        }
    }

    private static TableTestItem[] CreateItems()
    {
        return
        [
            CreateItem()
        ];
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
