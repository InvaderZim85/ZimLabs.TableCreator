using ZimLabs.TableCreator.Internal.Metadata;
using ZimLabs.TableCreator.Internal.Rendering;
using ZimLabs.TableCreator.Internal.Sources;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Extensions;

/// <summary>
/// Contains extension methods that support converting object values into list or table-oriented representations.
/// </summary>
public static class ObjectValueExtensions
{
    /// <summary>
    /// Provides extension members for creating and saving list or table representations of an object value.
    /// </summary>
    /// <typeparam name="T">The reference type of the object value.</typeparam>
    /// <param name="value">The object value to render or save.</param>
    extension<T>(T value) where T : class
    {
        /// <summary>
        /// Creates a list representation of the current object value and returns it as a string.
        /// </summary>
        /// <param name="options">The options used to create and render the list. If null, the default options are used.</param>
        /// <returns>A string containing the rendered list representation of the current object value.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        public string CreateValueList(TableCreatorListOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(value);

            options ??= TableCreatorListOptions.Default;

            var builder = new ObjectValueModelBuilder(
                new ReflectionPropertyMetadataProvider());

            return builder.BuildValueList(value, options);
        }

        /// <summary>
        /// Creates a table representation of the current object value and returns it as a string.
        /// </summary>
        /// <param name="options">The options used to create and render the table. If null, the default options are used.</param>
        /// <returns>A string containing the rendered table representation of the current object value.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        public string CreateValueTable(TableCreatorOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(value);

            options ??= TableCreatorOptions.Default;

            var builder = new ObjectValueModelBuilder(
                new ReflectionPropertyMetadataProvider());

            var table = builder.BuildValueTable(value, options);
            var renderer = TableRendererFactory.Create(options.OutputType);

            return renderer.Render(table, options);
        }

        /// <summary>
        /// Creates a list representation of the current object value and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated list content to.</param>
        /// <param name="options">The options used to create and write the list. If null, the default options are used.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        public void SaveValue(
            string filePath,
            TableCreatorListOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorListOptions.Default;

            var content = value.CreateValueList(options);

            File.WriteAllText(filePath, content, options.Encoding);
        }

        /// <summary>
        /// Asynchronously creates a list representation of the current object value and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated list content to.</param>
        /// <param name="options">The options used to create and write the list. If null, the default options are used.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous write operation.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        public async Task SaveValueAsync(
            string filePath,
            TableCreatorListOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorListOptions.Default;

            var content = value.CreateValueList(options);

            await File.WriteAllTextAsync(
                filePath,
                content,
                options.Encoding,
                cancellationToken);
        }

        /// <summary>
        /// Creates a table representation of the current object value and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table content to.</param>
        /// <param name="options">The options used to create and write the table. If null, the default options are used.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        public void SaveValueAsTable(
            string filePath,
            TableCreatorOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = value.CreateValueTable(options);

            File.WriteAllText(filePath, content, options.Encoding);
        }

        /// <summary>
        /// Asynchronously creates a table representation of the current object value and writes it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to write the generated table content to.</param>
        /// <param name="options">The options used to create and write the table. If null, the default options are used.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous write operation.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        public async Task SaveValueAsTableAsync(
            string filePath,
            TableCreatorOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            options ??= TableCreatorOptions.Default;

            var content = value.CreateValueTable(options);

            await File.WriteAllTextAsync(
                filePath,
                content,
                options.Encoding,
                cancellationToken);
        }
    }
}