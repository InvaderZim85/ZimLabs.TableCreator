using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Rendering;

/// <summary>
/// Provides factory methods for creating table renderers based on the configured output format.
/// </summary>
/// <remarks>
/// Resolves an <see cref="ITableRenderer"/> implementation for supported <see cref="OutputType"/> values,
/// allowing table model creation and rendering logic to remain separated.
/// </remarks>
internal sealed class TableRendererFactory
{
    /// <summary>
    /// Creates a table renderer for the specified output type.
    /// </summary>
    /// <param name="outputType">The output format for which a renderer should be created.</param>
    /// <returns>An <see cref="ITableRenderer"/> implementation for the specified output type.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="outputType"/> is not a supported value.</exception>
    public static ITableRenderer Create(OutputType outputType)
    {
        return outputType switch
        {
            OutputType.Default => new AsciiTableRenderer(),
            OutputType.Markdown => new MarkdownTableRenderer(),
            OutputType.Csv => new DelimitedTableRenderer(),
            _ => throw new ArgumentOutOfRangeException(nameof(outputType), outputType, null)
        };
    }
}