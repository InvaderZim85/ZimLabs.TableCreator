using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Abstractions;

/// <summary>
/// Defines a renderer that converts a table model into a string representation.
/// </summary>
/// <remarks>
/// Implementations provide format-specific rendering behavior based on the supplied table creation options.
/// </remarks>
internal interface ITableRenderer
{
    /// <summary>
    /// Renders the specified table model using the supplied table creation options.
    /// </summary>
    /// <param name="table">The table model containing the columns and rows to render.</param>
    /// <param name="options">The options that control the output format and rendering behavior.</param>
    /// <returns>The rendered table as a string.</returns>
    string Render(TableModel table, TableCreatorOptions options);
}