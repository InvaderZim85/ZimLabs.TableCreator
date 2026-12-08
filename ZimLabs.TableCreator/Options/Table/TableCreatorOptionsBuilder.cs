using System.Globalization;
using System.Text;

namespace ZimLabs.TableCreator.Options.Table;

/// <summary>
/// Provides common option builder functionality for table output formats.
/// </summary>
/// <typeparam name="TBuilder">The concrete builder type.</typeparam>
public abstract class TableCreatorOptionsBuilder<TBuilder>
    where TBuilder : TableCreatorOptionsBuilder<TBuilder>
{
    /// <summary>
    /// Stores the table creator options being configured by the builder.
    /// </summary>
    private TableCreatorOptions _options;

    /// <summary>
    /// Gets the table creator options currently configured by the builder.
    /// </summary>
    protected TableCreatorOptions Options => _options;

    /// <summary>
    /// Initializes a new instance of the builder with the specified table creator options.
    /// </summary>
    /// <param name="options">The initial table creator options for the builder.</param>
    protected TableCreatorOptionsBuilder(TableCreatorOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Updates the builder with the specified table creator options.
    /// </summary>
    /// <param name="options">The table creator options to apply.</param>
    protected void Update(TableCreatorOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Enables row numbers using the specified column name.
    /// </summary>
    /// <param name="columnName">The row number column name.</param>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithRowNumbers(string columnName = "#")
    {
        _options = _options with
        {
            PrintRowNumbers = true,
            RowNumbersColumnName = columnName
        };

        return Self;
    }

    /// <summary>
    /// Disables row numbers.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithoutRowNumbers()
    {
        _options = _options with
        {
            PrintRowNumbers = false
        };

        return Self;
    }

    /// <summary>
    /// Sets the encoding used when writing generated table output to a file.
    /// </summary>
    /// <param name="encoding">The encoding to use.</param>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithEncoding(Encoding encoding)
    {
        ArgumentNullException.ThrowIfNull(encoding);

        _options = _options with
        {
            Encoding = encoding
        };

        return Self;
    }

    /// <summary>
    /// Sets the culture used for culture-sensitive formatting.
    /// </summary>
    /// <param name="culture">The culture to use.</param>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithCulture(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        _options = _options with
        {
            Culture = culture
        };

        return Self;
    }

    /// <summary>
    /// Sets column metadata overrides.
    /// </summary>
    /// <param name="overrides">The column overrides to use.</param>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithOverrides(IReadOnlyList<ColumnOverride> overrides)
    {
        ArgumentNullException.ThrowIfNull(overrides);

        _options = _options with
        {
            Overrides = overrides
        };

        return Self;
    }

    /// <summary>
    /// Builds the immutable table creator options instance.
    /// </summary>
    /// <returns>The configured options.</returns>
    public TableCreatorOptions Build() => _options;

    /// <summary>
    /// Gets the current builder instance cast to the concrete builder type.
    /// </summary>
    private TBuilder Self => (TBuilder)this;
}
