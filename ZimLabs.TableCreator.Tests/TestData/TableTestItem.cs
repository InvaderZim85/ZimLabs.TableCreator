using ZimLabs.TableCreator.Attributes;
using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Tests.TestData;

internal sealed class TableTestItem
{
    [Appearance(DisplayName = "ID", TextAlign = TextAlign.Right, Order = 1)]
    public int Id { get; init; }

    [Appearance(DisplayName = "Name", Order = 2)]
    public required string Name { get; init; }

    [Appearance(DisplayName = "Birthday", Format = "yyyy-MM-dd", Order = 3)]
    public DateTime Birthday { get; init; }

    [IgnoreProperty]
    public string IgnoredValue { get; init; } = "Should not be rendered";
}