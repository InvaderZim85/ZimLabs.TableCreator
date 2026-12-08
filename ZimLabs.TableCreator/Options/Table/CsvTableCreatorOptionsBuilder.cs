using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Table;

/// <summary>
/// Builds table creator options for CSV output.
/// </summary>
public sealed class CsvTableCreatorOptionsBuilder : TableCreatorOptionsBuilder<CsvTableCreatorOptionsBuilder>
{
    /// <inheritdoc/>
    internal CsvTableCreatorOptionsBuilder() : base(TableCreatorOptions.Csv) { }

    /// <summary>
    /// Initializes a new CSV options builder from the specified options.
    /// </summary>
    /// <param name="options">The table creator options to initialize the builder from.</param>
    internal CsvTableCreatorOptionsBuilder(TableCreatorOptions options) : base(options with
    {
        OutputType = OutputType.Csv
    }) { }

    /// <summary>
    /// Sets the delimiter used for CSV output.
    /// </summary>
    /// <param name="delimiter">The delimiter to use for separating CSV values.</param>
    /// <returns>The current builder instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="delimiter"/> is null, empty, whitespace, contains a control character, or contains a quotation mark.</exception>
    public CsvTableCreatorOptionsBuilder WithDelimiter(string delimiter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(delimiter);

        foreach (var character in delimiter)
            ValidateDelimiter(character);

        Update(Options with
        {
            Delimiter = delimiter
        });

        return this;
    }

    /// <summary>
    /// Sets the delimiter character used to separate values in the CSV output.
    /// </summary>
    /// <param name="delimiter">The delimiter character to use.</param>
    /// <returns>The current builder instance.</returns>
    public CsvTableCreatorOptionsBuilder WithDelimiter(char delimiter)
    {
        ValidateDelimiter(delimiter);

        Update(Options with
        {
            Delimiter = delimiter.ToString()
        });

        return this;
    }

    /// <summary>
    /// Includes the CSV header row.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public CsvTableCreatorOptionsBuilder WithHeader()
    {
        Update(Options with
        {
            IncludeCsvHeader = true
        });

        return this;
    }

    /// <summary>
    /// Omits the CSV header row.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public CsvTableCreatorOptionsBuilder WithoutHeader()
    {
        Update(Options with
        {
            IncludeCsvHeader = false
        });

        return this;
    }

    /// <summary>
    /// Always quotes text values in CSV output.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public CsvTableCreatorOptionsBuilder AlwaysQuoteText()
    {
        Update(Options with
        {
            AlwaysQuoteCsvText = true
        });

        return this;
    }

    /// <summary>
    /// Quotes text values only when required for valid CSV output.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public CsvTableCreatorOptionsBuilder QuoteTextOnlyWhenRequired()
    {
        Update(Options with
        {
            AlwaysQuoteCsvText = false
        });

        return this;
    }

    /// <summary>
    /// Validates that the specified CSV delimiter is allowed.
    /// </summary>
    /// <param name="delimiter">The delimiter character to validate.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="delimiter"/> is a control character or a quotation mark.</exception>
    private static void ValidateDelimiter(char delimiter)
    {
        if (char.IsControl(delimiter))
        {
            throw new ArgumentException("The CSV delimiter must not be a control character.", nameof(delimiter));
        }

        if (delimiter == '"')
        {
            throw new ArgumentException("The CSV delimiter must not be a quotation mark.", nameof(delimiter));
        }
    }
}