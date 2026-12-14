using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlexibleEnums.Json;

/// <summary>
/// A <see cref="JsonConverterFactory"/> that creates <see cref="FlexibleEnumConverter{TEnum}"/>
/// instances for any enum type. Add the factory to <see cref="JsonSerializerOptions.Converters"/>
/// once to apply it to every enum.
/// </summary>
/// <example>
/// <code>
/// // Apply to all enums with default options
/// options.Converters.Add(new FlexibleEnumConverterFactory());
///
/// // Or with shared options
/// options.Converters.Add(new FlexibleEnumConverterFactory(new FlexibleEnumConverterOptions
/// {
///     AllowIntegerValues = true,
///     NamingPolicy = JsonNamingPolicy.CamelCase
/// }));
/// </code>
/// </example>
/// <remarks>
/// Creating a converter for a type that is only known at run time requires reflection and runtime
/// code generation, which trimming and native AOT do not support. Applications that use either must
/// register <see cref="FlexibleEnumConverter{TEnum}"/> for each enum type.
/// </remarks>
public sealed class FlexibleEnumConverterFactory : JsonConverterFactory
{
    private readonly FlexibleEnumConverterOptions? _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlexibleEnumConverterFactory"/> class
    /// with default options.
    /// </summary>
    [RequiresDynamicCode("Creating converters for enum types discovered at run time is not compatible with native AOT. Register FlexibleEnumConverter<TEnum> directly for each enum type.")]
    [RequiresUnreferencedCode("Creating converters for enum types discovered at run time is not compatible with trimming. Register FlexibleEnumConverter<TEnum> directly for each enum type.")]
    public FlexibleEnumConverterFactory()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlexibleEnumConverterFactory"/> class
    /// with the specified options.
    /// </summary>
    /// <param name="options">The options to apply to all created converters.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    [RequiresDynamicCode("Creating converters for enum types discovered at run time is not compatible with native AOT. Register FlexibleEnumConverter<TEnum> directly for each enum type.")]
    [RequiresUnreferencedCode("Creating converters for enum types discovered at run time is not compatible with trimming. Register FlexibleEnumConverter<TEnum> directly for each enum type.")]
    public FlexibleEnumConverterFactory(FlexibleEnumConverterOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsEnum;

    /// <inheritdoc />
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Callers are warned by the constructors' RequiresUnreferencedCode; trimmed apps register converters directly.")]
    [UnconditionalSuppressMessage("Trimming", "IL2071", Justification = "Callers are warned by the constructors' RequiresUnreferencedCode; trimmed apps register converters directly.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Callers are warned by the constructors' RequiresDynamicCode; AOT apps register converters directly.")]
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(FlexibleEnumConverter<>).MakeGenericType(typeToConvert);

        try
        {
            return _options is null
                ? (JsonConverter)Activator.CreateInstance(converterType)!
                : (JsonConverter)Activator.CreateInstance(converterType, _options)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // Activator wraps constructor failures; surface the validation exception itself.
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
