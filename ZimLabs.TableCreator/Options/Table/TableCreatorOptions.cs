using System.Globalization;
using System.Text;

using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Table;

/// <summary>
/// Defines the configuration used when creating table output.
/// </summary>
/// <remarks>
/// Controls how generated tables are formatted, including output format selection,
/// header handling, delimiters, text encapsulation, encoding, culture-specific
/// formatting, line numbering, and metadata overrides.
/// </remarks>
public sealed record TableCreatorOptions
{
    /// <summary>
    /// Creates a builder for the default table output format.
    /// </summary>
    /// <returns>A builder for default table creator options.</returns>
    public static DefaultTableCreatorOptionsBuilder ForDefault() => new();

    /// <summary>
    /// Creates a builder for Markdown table output.
    /// </summary>
    /// <returns>A builder for Markdown table creator options.</returns>
    public static MarkdownTableCreatorOptionsBuilder ForMarkdown() => new();

    /// <summary>
    /// Creates a builder for CSV table output.
    /// </summary>
    /// <returns>A builder for CSV table creator options.</returns>
    public static CsvTableCreatorOptionsBuilder ForCsv() => new();
    
    /// <summary>
    /// Creates a CSV builder initialized with this options instance.
    /// </summary>
    /// <returns>A CSV builder initialized with this options instance.</returns>
    public CsvTableCreatorOptionsBuilder ToCsvBuilder() => new(this);

    /// <summary>
    /// Creates a Markdown builder initialized with this options instance.
    /// </summary>
    /// <returns>A Markdown builder initialized with this options instance.</returns>
    public MarkdownTableCreatorOptionsBuilder ToMarkdownBuilder() => new(this);

    /// <summary>
    /// Creates a default output builder initialized with this options instance.
    /// </summary>
    /// <returns>A default output builder initialized with this options instance.</returns>
    public DefaultTableCreatorOptionsBuilder ToDefaultBuilder() => new(this);
    
    /// <summary>
    /// Gets the default table creation options.
    /// </summary>
    /// <value>
    /// A default <see cref="TableCreatorOptions" /> instance.
    /// </value>
    /// <remarks>
    /// This instance is used when no custom options are supplied for table creation or saving operations.
    /// </remarks>
    public static TableCreatorOptions Default { get; } = new();

    /// <summary>
    /// Gets the predefined table creation options for Markdown output.
    /// </summary>
    /// <value>
    /// A <see cref="TableCreatorOptions" /> instance configured with <see cref="Enums.OutputType.Markdown" />.
    /// </value>
    /// <remarks>
    /// This instance is intended for operations that should generate Markdown-formatted tables without requiring custom output type configuration.
    /// </remarks>
    public static TableCreatorOptions Markdown { get; } = new()
    {
        OutputType = OutputType.Markdown
    };

    /// <summary>
    /// Gets the predefined table creation options for CSV output.
    /// </summary>
    /// <value>
    /// A <see cref="TableCreatorOptions" /> instance configured to use <see cref="OutputType.Csv" />.
    /// </value>
    /// <remarks>
    /// This instance provides the standard configuration for generating comma-separated value output.
    /// </remarks>
    public static TableCreatorOptions Csv { get; } = new()
    {
        OutputType = OutputType.Csv
    };

    /// <summary>
    /// Gets the table output format used when generating content.
    /// </summary>
    /// <value>
    /// The selected output format. The default value is <see cref="Enums.OutputType.Default" />.
    /// </value>
    /// <remarks>
    /// This value determines how the generated table is formatted, such as default text output, Markdown, or CSV.
    /// </remarks>
    public OutputType OutputType { get; init; } = OutputType.Default;

    /// <summary>
    /// Gets a value indicating whether row numbers are included in the generated table output.
    /// </summary>
    /// <value>
    /// true to add a leading row-number column to the output; otherwise, false. The default value is false.
    /// </value>
    /// <remarks>
    /// When enabled, each rendered data row is prefixed with its row number. For CSV output, the header row includes a leading row-number header when headers are enabled.
    /// </remarks>
    public bool PrintRowNumbers { get; init; }

    /// <summary>
    /// Gets the header text used for the row number column.
    /// </summary>
    /// <value>
    /// The name displayed for the row header column when line numbers are printed.
    /// </value>
    /// <remarks>
    /// This value is used only when row numbering is enabled.
    /// </remarks>
    public string RowNumbersColumnName { get; init; } = "#";

    /// <summary>
    /// Gets a value indicating whether a header row is included when generating CSV output.
    /// </summary>
    /// <value>
    /// true to include a header row in CSV output; otherwise, false to omit the CSV header row.
    /// The default value is true.
    /// </value>
    /// <remarks>
    /// This option only affects CSV output.
    /// When set to false, the generated CSV content starts directly with the first data row.
    /// If line numbers are enabled, the row-number header is also omitted.
    /// </remarks>
    public bool IncludeCsvHeader { get; init; } = true;

    /// <summary>
    /// Gets the string used to separate column values in delimited output.
    /// </summary>
    /// <value>
    /// The delimiter string used between fields. The default value is a semicolon.
    /// </value>
    /// <remarks>
    /// This value is used when rendering CSV output and when determining whether a field must be escaped because it contains the delimiter.
    /// </remarks>
    public string Delimiter { get; init; } = ";";

    /// <summary>
    /// Gets a value indicating whether text values are always enclosed when generating CSV output.
    /// </summary>
    /// <value>
    /// true to enclose all text values in CSV output; otherwise, false to enclose only values that require escaping.
    /// The default value is true.
    /// </value>
    /// <remarks>
    /// This option only affects CSV output.
    /// When set to false, plain text values are written without enclosing quotes. Values are still quoted when required
    /// for valid CSV output, such as when they contain the configured delimiter, line breaks, or quote characters.
    /// </remarks>
    public bool AlwaysQuoteCsvText { get; init; } = true;

    /// <summary>
    /// Gets the text encoding used when writing generated table output to a file.
    /// </summary>
    /// <value>
    /// The encoding applied to saved table content, defaulting to UTF-8.
    /// </value>
    /// <remarks>
    /// This setting affects file output operations and determines how characters are represented in the written content.
    /// </remarks>
    public Encoding Encoding { get; init; } = Encoding.UTF8;

    /// <summary>
    /// Gets the culture used when formatting culture-sensitive values in generated table output.
    /// </summary>
    /// <value>
    /// The culture information applied to formatting operations, defaulting to the current culture.
    /// </value>
    /// <remarks>
    /// This setting affects values such as numbers, dates, times, and other formatted content that depend on cultural conventions.
    /// </remarks>
    public CultureInfo Culture { get; init; } = CultureInfo.CurrentCulture;

    /// <summary>
    /// Gets the collection of attribute overrides applied when creating the table model.
    /// </summary>
    /// <value>
    /// A read-only list of override entries that replace or adjust the appearance metadata for matching source properties or data columns.
    /// </value>
    /// <remarks>
    /// Each entry is matched by property or column name and can be used to customize table output metadata such as display behavior, ordering, alignment, or visibility.
    /// </remarks>
    public IReadOnlyList<ColumnOverride> Overrides { get; init; } = [];
}