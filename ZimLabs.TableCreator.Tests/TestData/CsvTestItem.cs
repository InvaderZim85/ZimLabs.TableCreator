using ZimLabs.TableCreator.Attributes;

namespace ZimLabs.TableCreator.Tests.TestData;

internal sealed class CsvTestItem
{
    [Appearance(Order = 1)]
    public required string Name { get; init; }

    [Appearance(Order = 2)]
    public required string Description { get; init; }
}