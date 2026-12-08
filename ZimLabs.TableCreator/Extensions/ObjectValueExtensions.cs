using ZimLabs.TableCreator.Internal.Metadata;
using ZimLabs.TableCreator.Internal.Rendering;
using ZimLabs.TableCreator.Internal.Sources;
using ZimLabs.TableCreator.Options.Lists;
using ZimLabs.TableCreator.Options.Table;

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
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public string CreateValueList(TableCreatorListOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(value);
            ThrowIfGenericEnumerable(value);

            options ??= TableCreatorListOptions.Bullets;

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
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public string CreateValueTable(TableCreatorOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(value);
            ThrowIfGenericEnumerable(value);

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
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public void SaveValue(
            string filePath,
            TableCreatorListOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ThrowIfGenericEnumerable(value);

            options ??= TableCreatorListOptions.Bullets;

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
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public async Task SaveValueAsync(
            string filePath,
            TableCreatorListOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ThrowIfGenericEnumerable(value);

            options ??= TableCreatorListOptions.Bullets;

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
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public void SaveValueAsTable(
            string filePath,
            TableCreatorOptions? options = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ThrowIfGenericEnumerable(value);

            options ??= TableCreatorOptions.Default;

            var content = value.CreateValueTable(options);

            File.WriteAllText(filePath, content, options.Encoding);
        }

        /// <summary>
        /// Asynchronously creates a table representation of the current object value and saves it to the specified file.
        /// </summary>
        /// <param name="filePath">The path of the file to which the table representation is written.</param>
        /// <param name="options">The options used to create and write the table. If null, the default options are used.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous write operation.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is null, empty, or consists only of white-space characters.</exception>
        /// <exception cref="ArgumentNullException">Thrown when the current object value is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
        public async Task SaveValueAsTableAsync(
            string filePath,
            TableCreatorOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ThrowIfGenericEnumerable(value);

            options ??= TableCreatorOptions.Default;

            var content = value.CreateValueTable(options);

            await File.WriteAllTextAsync(
                filePath,
                content,
                options.Encoding,
                cancellationToken);
        }
    }

    /// <summary>
    /// Throws an exception when the specified value is an array or implements a generic enumerable interface.
    /// </summary>
    /// <param name="value">The value to inspect. If null, no exception is thrown.</param>
    /// <typeparam name="T">The type of the value to inspect.</typeparam>
    /// <exception cref="InvalidOperationException">Thrown when the specified value is an array or implements IEnumerable&lt;T&gt;, excluding strings.</exception>
    private static void ThrowIfGenericEnumerable<T>(T value)
    {
        if (value is null)
            return;

        if (IsGenericEnumerable(value.GetType()))
        {
            throw new InvalidOperationException(
                "The specified type is not supported by this method. Please choose \"CreateTable\" or \"SaveTable\" instead.");
        }
    } 

    /// <summary>
    /// Determines whether the specified type represents an array or implements a generic enumerable interface, excluding strings.
    /// </summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns>True if the specified type is an array or implements IEnumerable&lt;T&gt;; otherwise, false.</returns>
    private static bool IsGenericEnumerable(Type type)
    {
        if (type == typeof(string))
            return false;

        if (type.IsArray)
            return true;

        return type
            .GetInterfaces()
            .Any(i => i.IsGenericType &&
                      i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    }
}