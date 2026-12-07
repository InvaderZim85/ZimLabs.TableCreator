using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options;

/// <summary>
/// Defines presentation settings for a table column, including its display name, value format, text alignment, and display order.
/// </summary>
/// <param name="DisplayName">The text shown as the column heading. An empty value indicates that the default column name may be used.</param>
/// <param name="Format">The format string applied to values displayed in the column. An empty value indicates default formatting.</param>
/// <param name="TextAlign">The horizontal alignment used for the column content.</param>
/// <param name="Order">The relative display order of the column. A value of -1 indicates the default order.</param>
public sealed record ColumnAppearance(
    string DisplayName = "",
    string Format = "",
    TextAlign TextAlign = TextAlign.Left,
    int Order = -1);