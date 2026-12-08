using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Lists;
using ZimLabs.TableCreator.Options.Table;

namespace Demo;

internal static class Program
{
    private static void Main()
    {
        TableTest();

        ListTest();

        SingleClassEntryTest();

        AnonymousTest();

        SingleAnonymousEntryTest();

        EmptyListTest();

        EmptyEntryTest();

        WrongMethodTest();

        CsvEncapsulateContentTest();
    }

    private static void TableTest()
    {
        // Create a table
        var dataTable = Helper.CreatePersonTable();

        // Add some attributes to override the original behavior
        var overrides = new List<ColumnOverride>
        {
            // Normal version with CTOR
            new("Id", new ColumnAppearance(Order: 1, TextAlign: TextAlign.Left)),
            new("Name", new ColumnAppearance(Order: 3)),
            // Version with methods
            ColumnOverride.Configure("Title", new ColumnAppearance(Order: 2)),
            ColumnOverride.IgnoreColumn("DepartmentId"),
            ColumnOverride.Configure("Locked", new ColumnAppearance(DisplayName: "User locked", Order: 4)),
            ColumnOverride.Configure("SomeValue", new ColumnAppearance(DisplayName: "Some value", Order: 5, Format: "N0")),
            ColumnOverride.Configure("SomeDate", new ColumnAppearance("Some date", Order: 6, Format: "yyyy-MM-dd HH:mm:ss"))
        };

        Console.WriteLine("DataTable Test");
        Console.WriteLine("==============");
        foreach (var outputType in Enum.GetValues<OutputType>())
        {
            var tmpValue = $"Output type: {outputType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            Console.WriteLine(dataTable.CreateTable(new TableCreatorOptions
            {
                OutputType = outputType,
                Overrides = overrides
            }));
        }
    }

    private static void ListTest()
    {
        var dummyList = Helper.CreatePersonList();

        Console.WriteLine("Class list");
        Console.WriteLine("==========");
        foreach (var outputType in Enum.GetValues<OutputType>())
        {
            var tmpValue = $"Output type: {outputType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            Console.WriteLine(dummyList.CreateTable(new TableCreatorOptions
            {
                OutputType = outputType
            }));
        }
    }

    private static void SingleClassEntryTest()
    {
        var entry = Helper.CreatePersonEntry();

        Console.WriteLine("Single class entry (with alignment)");
        Console.WriteLine("===================================");
        foreach (var listType in Enum.GetValues<ListType>())
        {
            var tmpValue = $"List type: {listType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            Console.WriteLine(entry.CreateValueList(new TableCreatorListOptions
            {
                ListType = listType,
                AlignProperties = true
            }));
        }

        Console.WriteLine("Single class entry (w/o alignment)");
        Console.WriteLine("==================================");
        foreach (var listType in Enum.GetValues<ListType>())
        {
            var tmpValue = $"List type: {listType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            Console.WriteLine(entry.CreateValueList(new TableCreatorListOptions
            {
                ListType = listType
            }));
        }
    }

    private static void AnonymousTest()
    {
        var list = Helper.CreatePersonList().Select(s => new
        {
            s.Id,
            s.Name,
            s.Title,
            s.DepartmentId,
            s.Locked
        }).ToList();

        Console.WriteLine("Anonymous list");
        Console.WriteLine("==============");
        foreach (var outputType in Enum.GetValues<OutputType>())
        {
            var tmpValue = $"Output type: {outputType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            Console.WriteLine(list.CreateTable(new TableCreatorOptions
            {
                OutputType = outputType
            }));
        }
    }

    private static void SingleAnonymousEntryTest()
    {
        var entry = Helper.CreatePersonList().Select(s => new
        {
            s.Id,
            s.Name,
            s.Title,
            s.DepartmentId,
            s.Locked
        }).FirstOrDefault();

        Console.WriteLine("Single anonymous entry test (with alignment)");
        Console.WriteLine("============================================");
        foreach (var listType in Enum.GetValues<ListType>())
        {
            var tmpValue = $"List type: {listType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));
            
            var options = listType is ListType.Bullets
                ? TableCreatorListOptions.ForBullet().WithPropertyAlignment().Build()
                : TableCreatorListOptions.ForNumber().WithPropertyAlignment().Build();
            
            Console.WriteLine(entry!.CreateValueList(options));
        }

        Console.WriteLine("Single anonymous entry test (w/o alignment)");
        Console.WriteLine("===========================================");
        foreach (var listType in Enum.GetValues<ListType>())
        {
            var tmpValue = $"List type: {listType}";
            Console.WriteLine(tmpValue);
            Console.WriteLine("-".PadRight(tmpValue.Length, '-'));

            var options = listType is ListType.Bullets
                ? TableCreatorListOptions.ForBullet().WithoutPropertyAlignment().Build()
                : TableCreatorListOptions.ForNumber().WithoutPropertyAlignment().Build();

            Console.WriteLine(entry!.CreateValueList(options));
        }
    }

    private static void EmptyListTest()
    {
        Console.WriteLine("Empty list test");
        Console.WriteLine("===============");
        List<Person>? emptyList = null;

        try
        {
            _ = emptyList!.CreateTable(TableCreatorOptions.Default);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Empty list test failed. Message: {ex.Message}");
        }

        Console.WriteLine();
    }

    private static void EmptyEntryTest()
    {
        Console.WriteLine("Empty entry test");
        Console.WriteLine("================");

        Person? person = null;

        try
        {
            _ = person!.CreateValueTable(TableCreatorOptions.Default);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Empty entry test failed. Message: {ex.Message}");
        }

        Console.WriteLine();
    }

    private static void WrongMethodTest()
    {
        Console.WriteLine("Wrong method test");
        Console.WriteLine("=================");

        var persons = Helper.CreatePersonList();

        try
        {
            persons.CreateValueList(TableCreatorListOptions.Numbers);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Wrong method test failed: Message: {ex.Message}");
        }

        Console.WriteLine();
    }

    private static void CsvEncapsulateContentTest()
    {
        Console.WriteLine("CSV - Encapsulate content test (only name)");
        Console.WriteLine("==========================================");

        var persons = Helper.CreatePersonList();

        var content = persons.CreateTable(TableCreatorOptions.Csv);

        Console.WriteLine(content);

        Console.WriteLine("CSV - Encapsulate content test (all text values)");
        Console.WriteLine("================================================");

        var options = TableCreatorOptions
            .ForCsv()
            .AlwaysQuoteText()
            .Build();
        
        content = persons.CreateTable(options);

        Console.WriteLine(content);
    }
}

