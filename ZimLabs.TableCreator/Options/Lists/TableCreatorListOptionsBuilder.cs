using System.Globalization;
using System.Text;

namespace ZimLabs.TableCreator.Options.Lists;

/// <summary>
/// Provides common builder functionality for configuring value-list output options.
/// </summary>
/// <typeparam name="TBuilder">The concrete list options builder type.</typeparam>
public abstract class TableCreatorListOptionsBuilder<TBuilder>
    where TBuilder : TableCreatorListOptionsBuilder<TBuilder>
{
    /// <summary>
    /// Stores the list creation options being configured by the builder.
    /// </summary>
    private TableCreatorListOptions _options;

    /// <summary>
    /// Gets the list creation options currently configured by the builder.
    /// </summary>
    protected TableCreatorListOptions Options => _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="TableCreatorListOptionsBuilder{TBuilder}"/> class.
    /// </summary>
    /// <param name="options">The initial list creation options for the builder.</param>
    protected TableCreatorListOptionsBuilder(TableCreatorListOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Updates the builder with the specified list creation options.
    /// </summary>
    /// <param name="options">The list creation options to apply.</param>
    protected void Update(TableCreatorListOptions options)
    {
        _options = options;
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
    /// Always aligns the properties in the output.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithPropertyAlignment()
    {
        Update(Options with
        {
            AlignProperties = true
        });

        return Self;
    }

    /// <summary>
    /// Does not align the properties in the output.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public TBuilder WithoutPropertyAlignment()
    {
        Update(Options with
        {
            AlignProperties = false
        });

        return Self;
    }
    

    /// <summary>
    /// Builds the immutable table creator list options instance.
    /// </summary>
    /// <returns>The configured options.</returns>
    public TableCreatorListOptions Build() => _options;

    /// <summary>
    /// Gets the current builder instance cast to the concrete builder type.
    /// </summary>
    private TBuilder Self => (TBuilder)this;
}