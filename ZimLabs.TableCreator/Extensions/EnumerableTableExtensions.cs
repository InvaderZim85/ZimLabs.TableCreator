using ZimLabs.TableCreator.Internal.Metadata;
using ZimLabs.TableCreator.Internal.Rendering;
using ZimLabs.TableCreator.Internal.Sources;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Extensions;

/// <summary>
/// Defines extension methods for creating and working with table representations from enumerable data sources.
/// </summary>
public static class EnumerableTableExtensions
{
    /// <summary>
    /// Provides table creation extension methods for sequences of reference type elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the source sequence.</typeparam>
    /// <param name="source">The sequence used as the data source for table generation.</param>
    extension<T>(IEnumerable<T> source) where T : class
    {
        /// <summary>
        /// Creates a table from the source sequence and returns it as a string.
        /// </summary>
        /// <param name="options">The options used to create and render the table. If null, the default options are used.</param>
        /// <returns>The rendered table as a string.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the source sequence is null.</exception>
        public string CreateTable(TableCreatorOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(source);

            options ??= TableCreatorOptions.Default;

            var builder = new EnumerableTableModelBuilder(
                new ReflectionPropertyMetadataProvider());

            var table = builder.Build(source, options);
            var renderer = TableRendererFactory.Create(options.OutputType);

            return renderer.Render(table, options);
        }

        /// <summary>
        /// Creates a table from the source sequence and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table to.</param>
        /// <param name="options">The options used to create and write the table. If null, the default options are used.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        public void SaveTable(
            string filePath,
            TableCreatorOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = source.CreateTable(options);

            File.WriteAllText(filePath, content, options.Encoding);
        }

        /// <summary>
        /// Asynchronously creates a table from the source sequence and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table to.</param>
        /// <param name="options">The options used to create and write the table. If null, the default options are used.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous write operation.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        public async Task SaveTableAsync(
            string filePath,
            TableCreatorOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = source.CreateTable(options);

            await File.WriteAllTextAsync(
                filePath,
                content,
                options.Encoding,
                cancellationToken);
        }
    }
}