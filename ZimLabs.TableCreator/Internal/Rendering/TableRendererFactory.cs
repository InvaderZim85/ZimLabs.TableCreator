using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Rendering;

internal sealed class TableRendererFactory
{
    public static ITableRenderer Create(OutputType outputType)
    {
        return outputType switch
        {
            OutputType.Default => new AsciiTableRenderer(),
            OutputType.Markdown => new MarkdownTableRenderer(),
            OutputType.Csv => new CsvTableRenderer(),
            _ => throw new ArgumentOutOfRangeException(nameof(outputType), outputType, null)
        };
    }
}