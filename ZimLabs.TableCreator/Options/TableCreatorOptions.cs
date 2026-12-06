using System.Globalization;
using System.Text;

using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options;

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
    public bool PrintLineNumbers { get; init; }

    /// <summary>
    /// Gets a value indicating whether a header row is included in the generated table output.
    /// </summary>
    /// <value>
    /// true to include column headers in the output; otherwise, false. The default value is true.
    /// </value>
    /// <remarks>
    /// When enabled, the renderer writes the table column display names before the data rows. For CSV output, line numbering also adds a leading row-number header when line numbers are enabled.
    /// </remarks>
    public bool AddHeader { get; init; } = true;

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
    /// Gets a value indicating whether text values are enclosed when generating table output.
    /// </summary>
    /// <value>
    /// true to encapsulate all text values; otherwise, false to encapsulate only values that require it.
    /// </value>
    /// <remarks>
    /// This option is primarily relevant for delimited output, such as CSV, where encapsulation helps preserve text containing delimiters, line breaks, or other special characters.
    /// </remarks>
    public bool EncapsulateText { get; init; }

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