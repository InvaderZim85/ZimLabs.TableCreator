namespace ZimLabs.TableCreator.Options;

/// <summary>
/// Defines an override for a table column, allowing its appearance metadata or visibility behavior to be replaced during table creation.
/// </summary>
/// <param name="SourceName">The name of the column to override.</param>
/// <param name="Appearance">The appearance settings to apply to the column.</param>
/// <param name="Ignore">A value indicating whether the column should be excluded from the generated table.</param>
public sealed record ColumnOverride(
    string SourceName,
    ColumnAppearance? Appearance = null,
    bool Ignore = false)
{
    /// <summary>
    /// Creates a column override that excludes the specified column from the generated table.
    /// </summary>
    /// <param name="sourceName">The name of the column to exclude.</param>
    /// <returns>A column override configured to ignore the specified column.</returns>
    public static ColumnOverride IgnoreColumn(string sourceName)
    {
        return new ColumnOverride(
            SourceName: sourceName,
            Appearance: new ColumnAppearance(),
            Ignore: true);
    }

    /// <summary>
    /// Creates a column override that applies the specified appearance settings to the specified column.
    /// </summary>
    /// <param name="sourceName">The name of the column to configure.</param>
    /// <param name="appearance">The appearance settings to apply to the column.</param>
    /// <returns>A column override configured with the specified appearance settings.</returns>
    public static ColumnOverride Configure(
        string sourceName,
        ColumnAppearance appearance)
    {
        return new ColumnOverride(
            SourceName: sourceName,
            Appearance: appearance,
            Ignore: false);
    }
}