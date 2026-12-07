# ZimLabs.TableCreator

[![GitHub release (latest by date)](https://img.shields.io/github/v/release/InvaderZim85/ZimLabs.TableCreator)](https://github.com/InvaderZim85/ZimLabs.TableCreator/releases) [![Nuget](https://img.shields.io/nuget/v/ZimLabs.TableCreator)](https://www.nuget.org/packages/ZimLabs.TableCreator/)

This library is not very special :) It takes a list of objects and creates an ASCII "table", markdown table or a CSV list. Very simple and straight forward.

---

**Content**

<!-- TOC -->

- [Install](#install)
- [Usage](#usage)
- [Known issues](#known-issues)
- [Changelog](#changelog)
    - [Version 4.0.0](#version-400)
    - [Version 3.1.1](#version-311)
    - [Version 3.1.0](#version-310)
    - [Version 3.0.0](#version-300)
    - [Version 2.1.1](#version-211)
    - [Version 2.1.0](#version-210)
    - [Version 2.0.2](#version-202)
    - [Version 2.0.1](#version-201)
    - [Version 2.0.0](#version-200)
    - [Version 1.5.0](#version-150)

<!-- /TOC -->

## Install

```
PM > Install-Package ZimLabs.TableCreator
```

## Usage

First create a class and configure the output with attributes:

```csharp
using ZimLabs.TableCreator.Attributes;
using ZimLabs.TableCreator.Enums;

internal sealed class Person
{
    [Appearance(Order = 1, TextAlign = TextAlign.Right)]
    public int Id { get; set; }

    [Appearance(Order = 3)]
    public string Name { get; set; } = string.Empty;

    [Appearance(Order = 2)]
    public string Title { get; set; } = string.Empty;

    [IgnoreProperty]
    public int DepartmentId { get; set; }

    [Appearance(DisplayName = "User locked", Order = 4)]
    public bool Locked { get; set; }

    [Appearance(DisplayName = "Some value", Format = "N0", Order = 5)]
    public int SomeValue { get; set; }

    [Appearance(DisplayName = "Some date", Format = "yyyy-MM-dd", Order = 6)]
    public DateTime SomeDate { get; set; }

    [Appearance(Order = 7)]
    public string? SomeNullableValue { get; set; }
}
```

> **Note**: If not all properties have an `Order` value, the following order is applied:
>
> 1. occurrence in the class
> 2. order according to `Order` value

Create some test data:

```csharp
var persons = new List<Person>
{
    new()
    {
        Id = 1,
        Name = "Max",
        Title = "Developer",
        DepartmentId = 10,
        Locked = false,
        SomeValue = 123456,
        SomeDate = new DateTime(2026, 12, 7),
        SomeNullableValue = null
    },
    new()
    {
        Id = 2,
        Name = "Anna",
        Title = "Product Owner",
        DepartmentId = 20,
        Locked = true,
        SomeValue = 987654,
        SomeDate = new DateTime(2026, 12, 8),
        SomeNullableValue = "Optional value"
    }
};
```

Create the default ASCII table:

```csharp
using ZimLabs.TableCreator.Extensions;
using ZimLabs.TableCreator.Options;

Console.WriteLine(persons.CreateTable());
```

Result:

```text
+----+---------------+------+-------------+------------+------------+-------------------+
| Id | Title         | Name | User locked | Some value | Some date  | SomeNullableValue |
+----+---------------+------+-------------+------------+------------+-------------------+
|  1 | Developer     | Max  | False       | 123,456    | 2026-12-07 |                   |
|  2 | Product Owner | Anna | True        | 987,654    | 2026-12-08 | Optional value    |
+----+---------------+------+-------------+------------+------------+-------------------+
```

Create a Markdown table:

```csharp
Console.WriteLine(persons.CreateTable(TableCreatorOptions.Markdown));
```

Result:

```markdown
| Id | Title | Name | User locked | Some value | Some date | SomeNullableValue |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Developer | Max | False | 123,456 | 2026-12-07 |  |
| 2 | Product Owner | Anna | True | 987,654 | 2026-12-08 | Optional value |
```

Create a CSV list:

```csharp
Console.WriteLine(persons.CreateTable(TableCreatorOptions.Csv));
```

Result:

```csv
Id;Title;Name;User locked;Some value;Some date;SomeNullableValue
1;"Developer";"Max";False;123,456;2026-12-07;
2;"Product Owner";"Anna";True;987,654;2026-12-08;"Optional value"
```

Configure the output with the builder API:

```csharp
var options = TableCreatorOptions
    .ForCsv()
    .WithDelimiter(',')
    .WithRowNumbers("No.")
    .QuoteTextOnlyWhenRequired()
    .Build();

Console.WriteLine(persons.CreateTable(options));
```

Result:

```csv
No.,Id,Title,Name,User locked,Some value,Some date,SomeNullableValue
1,1,Developer,Max,False,123,456,2026-12-07,
2,2,Product Owner,Anna,True,987,654,2026-12-08,Optional value
```

Create a value list for a single entry:

```csharp
var person = persons.First();

var listOptions = new TableCreatorListOptions
{
    ListType = ListType.Bullets,
    AlignProperties = true
};

Console.WriteLine(person.CreateValueList(listOptions));
```

Result:

```text
- Id...............: 1
- Title............: Developer
- Name.............: Max
- User locked......: False
- Some value.......: 123,456
- Some date........: 2026-12-07
- SomeNullableValue:
```

Create a numbered value list:

```csharp
var numberedListOptions = new TableCreatorListOptions
{
    ListType = ListType.Numbers,
    AlignProperties = false
};

Console.WriteLine(person.CreateValueList(numberedListOptions));
```

Result:

```text
1. Id: 1
2. Title: Developer
3. Name: Max
4. User locked: False
5. Some value: 123,456
6. Some date: 2026-12-07
7. SomeNullableValue:
```

Create a value table for a single entry:

```csharp
Console.WriteLine(person.CreateValueTable());
```

Result:

```text
+-------------------+------------+
| Key               | Value      |
+-------------------+------------+
| Id                | 1          |
| Title             | Developer  |
| Name              | Max        |
| User locked       | False      |
| Some value        | 123,456    |
| Some date         | 2026-12-07 |
| SomeNullableValue |            |
+-------------------+------------+
```

Save output to files:

```csharp
persons.SaveTable("persons.txt");

persons.SaveTable(
    "persons.csv",
    TableCreatorOptions
        .ForCsv()
        .WithDelimiter(';')
        .Build());

person.SaveValue("person.txt");

person.SaveValueAsTable("person-table.txt");
```

For more examples take a look at the demo project.

## Known issues

Currently, it's possible to call the methods for a single entry with a list:

```csharp
// Wrong call
personList.CreateValueList();
```

~~I'll try to fix the bug in the next version (1.5).~~

Since I didn't find a solution to prevent calling the method for a single value, I included a check that throws an error when trying to call the method for a single value from a list.

If you call from a list a function, which was developed only for a single value, an `InvalidOperationException` with the following message will be thrown:

```
The specified type is not supported by this method. Please choose "CreateTable" or "SaveTable" instead.
```

Sorry for the inconvenience.

## Changelog

### Version 4.0.0

🚨🚨🚨 BREAKING CHANGE 🚨🚨🚨

Between the last version and this one the runtime environment has been changed. The new runtime environment is **.NET 11**.

This version does not only change the runtime environment. It also changes parts of the behavior and the recommended usage.

Behavior changes:

- The options are now immutable records and are configured with `init` properties or the new builder API.
- `AppearanceAttribute.Name` was replaced by `AppearanceAttribute.DisplayName`.
- Ignoring properties is now done with `[IgnoreProperty]`.
- CSV text values are quoted by default via `AlwaysQuoteCsvText = true`.
- CSV output quotes values when required for valid CSV output, for example when a value contains the configured delimiter, line breaks or quotation marks.
- Formatting is culture-aware. If a custom format is used, the culture from the options is applied.
- `null` and `DBNull` values are rendered as empty values.
- Predefined options are available via `TableCreatorOptions.Default`, `TableCreatorOptions.Markdown` and `TableCreatorOptions.Csv`.
- Builder methods are available via `TableCreatorOptions.ForDefault()`, `TableCreatorOptions.ForMarkdown()` and `TableCreatorOptions.ForCsv()`.
- The exception which is thrown when you call a *list* method for a single value was changed from `NotSupportedException` to `InvalidOperationException` (see [Known issue](#known-issues)).

Examples:

```csharp
var markdownOptions = TableCreatorOptions.Markdown;

Console.WriteLine(persons.CreateTable(markdownOptions));
```

```csharp
var csvOptions = TableCreatorOptions
    .ForCsv()
    .WithDelimiter(';')
    .WithRowNumbers()
    .QuoteTextOnlyWhenRequired()
    .Build();

Console.WriteLine(persons.CreateTable(csvOptions));
```

```csharp
var listOptions = new TableCreatorListOptions
{
    ListType = ListType.Numbers,
    AlignProperties = true
};

Console.WriteLine(person.CreateValueList(listOptions));

```

### Version 3.1.1

Minor changes of the options classes (`TableCreatorListOptions`, `TableCreatorOptions`): Added a new `ctor` which contains the desired output type (less typing ;) )

### Version 3.1.0

Removed the old *obsolete* methods (for more information see [Version 3.0.0](#version-300))

### Version 3.0.0

🚨🚨🚨 BREAKING CHANGE 🚨🚨🚨

Between the last version and this one the runtime environment has been changed! New runtime environment is **.NET 9**

Other changes:

- Code tidied up
- Property `EncapsulateText` added. If the value is set to `true`, every text value is automatically set in quotation marks, regardless of which attribute is set for the corresponding property.

**IMPORTANT**

Several methods have been given the obsolete attribute. These methods will be removed in the next version!

Why? The options have been moved to a separate class. This streamlines the actual code, as the other methods only functioned as "wrappers". The new options class also makes it easier to use, as you can see at a glance which options have been set.

### Version 2.1.1

- Option `addHeader` addded, with which you can decide whether the CSV content should contain a header line.
- Added classes for the various options to improve clarity (`TableCreateOptions` and `TableCreatorListOptions`).
- Appearance attribute adjusted. It is now possible to specify whether the content of a property should be encapsulate in quotation marks.

### Version 2.1.0

- Fixed some bugs:
    - Custom *format* was not used in some cases (`DataTable` functions)
    - Missing `null` check in the list functions
- Added .NET 8 support (multiple target frameworks). Now .NET 7 and .NET 8 are supported
- Minor changes under the hood (usage of the new C# 12 features)

### Version 2.0.2

- Added missing api documentation

### Version 2.0.1

- Fixed a bug in the `DataTable` CSV generator 

### Version 2.0.0

🚨🚨🚨 BREAKING CHANGE 🚨🚨🚨

Between the last version and this one the runtime environment has been changed! New runtime environment is **.NET 7**

Other changes:

- Added the support of `DataTable`

### Version 1.5.0

Added check function to the following methods

- `CreateValueTable`
- `SaveValue`
- `SaveValueAsTable`

The function checks if the given value is a list or not. If the value is a list an exception (`NotSupportedException`) will be thrown.

For more information see [Known issues](#known-issues).

I also removed the documentation for the classes, because the tool I use for that doesn't seem to cope with .NET Standard, so the documentation wasn't updated anymore.