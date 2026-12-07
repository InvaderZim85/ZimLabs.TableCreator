using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Metadata;

/// <summary>
/// Represents metadata used to describe how a source property is rendered in a generated table.
/// </summary>
/// <param name="Name">The original property name.</param>
/// <param name="DisplayName">The display name used for the table column.</param>
/// <param name="Format">The format string applied to the property value, if any.</param>
/// <param name="Ignore">A value indicating whether the property should be excluded from table generation.</param>
/// <param name="TextAlign">The text alignment applied to values in the generated column.</param>
/// <param name="Order">The sort order used to determine the column position.</param>
/// <param name="GetValue">A delegate that retrieves the property value from a source object.</param>
internal sealed record PropertyMetadata(
    string Name,
    string DisplayName,
    string Format,
    bool Ignore,
    TextAlign TextAlign,
    int Order,
    Func<object, object?> GetValue);