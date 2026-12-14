using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlexibleEnums.Json;

/// <summary>
/// A JSON converter for enum types that matches enum member names and aliases defined via
/// <see cref="EnumAliasAttribute"/> without regard to case, and optionally accepts integer values.
/// Serialization emits canonical tokens only (<see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/> or naming-policy-transformed names).
/// </summary>
/// <typeparam name="TEnum">The enum type to convert.</typeparam>
/// <remarks>
/// <para>
/// This converter supports the following input formats:
/// </para>
/// <list type="bullet">
///   <item><description>Enum member names (case-insensitive): <c>"Equals"</c>, <c>"equals"</c></description></item>
///   <item><description>Alias values defined via <see cref="EnumAliasAttribute"/>: <c>"eq"</c>, <c>"gte"</c></description></item>
///   <item><description>Canonical values defined via <see cref="System.Runtime.Serialization.EnumMemberAttribute"/>: <c>"equal_to"</c></description></item>
///   <item><description>Integer values (when <see cref="FlexibleEnumOptions.AllowIntegerValues"/> is enabled): <c>0</c>, <c>1</c></description></item>
/// </list>
/// <para>
/// Serialization writes the canonical token: <see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/> if specified,
/// otherwise the enum member name transformed by the configured naming policy (or unchanged if no policy).
/// </para>
/// </remarks>
public sealed class FlexibleEnumConverter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    /// <summary>
    /// Message format used when the token is not a string and integers are not allowed. Arguments: enum type name, token type.
    /// </summary>
    internal static readonly string ExpectedString = "Expected string for {0}, got {1}.";

    /// <summary>
    /// Message format used when the token is neither a string nor a number and integers are allowed. Arguments: enum type name, token type.
    /// </summary>
    internal static readonly string ExpectedStringOrNumber = "Expected string or number for {0}, got {1}.";

    /// <summary>
    /// Message format used when a number token is read and integers are not allowed. Arguments: enum type name.
    /// </summary>
    internal static readonly string NumbersNotAllowed = "Numeric JSON tokens are not allowed for {0}. Set AllowIntegerValues to true to enable.";

    /// <summary>
    /// Message format used when the enum's underlying type cannot be read from a number token. Arguments: underlying type, enum type name.
    /// </summary>
    internal static readonly string UnsupportedUnderlyingType = "Unsupported underlying type {0} for {1}.";

    /// <summary>
    /// Message format used when a number token does not fit the underlying type. Arguments: enum type name.
    /// </summary>
    internal static readonly string InvalidNumericValue = "Invalid numeric value for {0}.";

    /// <summary>
    /// Message format used when a value has no canonical token. Arguments: value, enum type name.
    /// </summary>
    internal static readonly string CannotSerialize = "Cannot serialize value '{0}' of {1}: no canonical representation available.";

    /// <summary>
    /// The size, in chars, of the stack buffer that is used on .NET 9 and later to read string tokens
    /// without allocating a string. Longer tokens are read with <c>GetString()</c>, which allocates.
    /// </summary>
    internal static readonly int StackBufferLength = 256;

    private readonly FlexibleEnumEngine<TEnum> _engine;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlexibleEnumConverter{TEnum}"/> class
    /// with default options.
    /// </summary>
    public FlexibleEnumConverter() : this(new FlexibleEnumConverterOptions())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlexibleEnumConverter{TEnum}"/> class
    /// with the specified options.
    /// </summary>
    /// <param name="options">The converter options.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when two members have conflicting aliases or canonical tokens, or when numeric EnumMember
    /// values are disallowed and a member has one.
    /// </exception>
    public FlexibleEnumConverter(FlexibleEnumConverterOptions options)
    {
        if (options is null)
            throw new ArgumentNullException(nameof(options));

        var namingPolicy = options.NamingPolicy;
        Func<string, string>? nameTransform = namingPolicy is null ? null : namingPolicy.ConvertName;

        _engine = new FlexibleEnumEngine<TEnum>(options, nameTransform);
    }

    /// <inheritdoc />
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => ParseStringToken(ref reader),
            JsonTokenType.Number => ParseNumber(ref reader),
            _ => throw new JsonException(
                string.Format(_engine.AllowIntegerValues ? ExpectedStringOrNumber : ExpectedString, typeof(TEnum).Name, reader.TokenType))
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        if (!_engine.TryFormat(value, out var canonical))
        {
            throw new JsonException(string.Format(CannotSerialize, value, typeof(TEnum).Name));
        }

        writer.WriteStringValue(canonical);
    }

    private TEnum ParseStringToken(ref Utf8JsonReader reader)
    {
#if NET9_0_OR_GREATER
        // A token never has more characters than UTF-8 bytes, so this length check guarantees the copy fits.
        var byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;

        if (byteLength <= StackBufferLength)
        {
            Span<char> buffer = stackalloc char[StackBufferLength];
            var written = reader.CopyString(buffer);

            return ParseString(buffer.Slice(0, written));
        }
#endif

        return ParseString(reader.GetString());
    }

#if NET9_0_OR_GREATER
    private TEnum ParseString(ReadOnlySpan<char> value)
    {
        if (_engine.TryParse(value, out var result, out var error))
            return result;

        throw new JsonException(error);
    }
#endif

    private TEnum ParseString(string? value)
    {
        if (_engine.TryParse(value, out var result, out var error))
            return result;

        throw new JsonException(error);
    }

    private TEnum ParseNumber(ref Utf8JsonReader reader)
    {
        if (!_engine.AllowIntegerValues)
        {
            throw new JsonException(string.Format(NumbersNotAllowed, typeof(TEnum).Name));
        }

        var underlyingType = _engine.EnumUnderlyingType;
        ulong bits;

        try
        {
            bits = underlyingType switch
            {
                Type t when t == typeof(sbyte) => unchecked((ulong)reader.GetSByte()),
                Type t when t == typeof(byte) => reader.GetByte(),
                Type t when t == typeof(short) => unchecked((ulong)reader.GetInt16()),
                Type t when t == typeof(ushort) => reader.GetUInt16(),
                Type t when t == typeof(int) => unchecked((ulong)reader.GetInt32()),
                Type t when t == typeof(uint) => reader.GetUInt32(),
                Type t when t == typeof(long) => unchecked((ulong)reader.GetInt64()),
                Type t when t == typeof(ulong) => reader.GetUInt64(),
                _ => throw new JsonException(string.Format(UnsupportedUnderlyingType, underlyingType, typeof(TEnum).Name))
            };
        }
        catch (FormatException ex)
        {
            throw new JsonException(string.Format(InvalidNumericValue, typeof(TEnum).Name), ex);
        }

        if (_engine.TryFromNumber(bits, out var result, out var error))
            return result;

        throw new JsonException(error);
    }
}
