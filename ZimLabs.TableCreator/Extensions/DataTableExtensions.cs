using System.Data;

using ZimLabs.TableCreator.Internal.Rendering;
using ZimLabs.TableCreator.Internal.Sources;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Extensions;

/// <summary>
/// Provides extension methods for working with <see cref="DataTable"/> instances in table creation scenarios.
/// </summary>
public static class DataTableExtensions
{
    /// <summary>
    /// Provides table creation extension members for a <see cref="DataTable"/>.
    /// </summary>
    /// <param name="table">The <see cref="DataTable"/> instance used to generate or save rendered table content.</param>
    extension(DataTable table)
    {
        /// <summary>
        /// Generates a string representation of the current <see cref="DataTable"/> using the specified rendering options.
        /// </summary>
        /// <param name="options">The options used to control table rendering. If <see langword="null"/>, the default options are used.</param>
        /// <returns>The rendered table content.</returns>
        /// <exception cref="ArgumentNullException">The current <see cref="DataTable"/> is <see langword="null"/>.</exception>
        public string CreateTable(TableCreatorOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(table);

            options ??= TableCreatorOptions.Default;

            var model = DataTableModelBuilder.Build(table, options);

            var renderer = TableRendererFactory.Create(options.OutputType);

            return renderer.Render(model, options);
        }

        /// <summary>
        /// Creates a table representation of the current <see cref="DataTable"/> and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table content to.</param>
        /// <param name="options">The options used to control table rendering and file encoding. If <see langword="null"/>, the default options are used.</param>
        /// <exception cref="ArgumentException"><paramref name="filePath"/> is <see langword="null"/>, empty, or consists only of white-space characters.</exception>
        public void SaveTable(
            string filePath,
            TableCreatorOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = table.CreateTable(options);

            File.WriteAllText(filePath, content, options.Encoding);
        }

        /// <summary>
        /// Asynchronously creates a table representation of the current <see cref="DataTable"/> and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table content to.</param>
        /// <param name="options">The options used to control table rendering and file encoding. If <see langword="null"/>, the default options are used.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous write operation.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        /// <exception cref="ArgumentException"><paramref name="filePath"/> is <see langword="null"/>, empty, or consists only of white-space characters.</exception>
        public async Task SaveTableAsync(
            string filePath,
            TableCreatorOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = table.CreateTable(options);

            await File.WriteAllTextAsync(
                filePath,
                content,
                options.Encoding,
                cancellationToken);
        }
    }
}