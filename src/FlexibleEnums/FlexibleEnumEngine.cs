using System.Diagnostics.CodeAnalysis;
using System.Globalization;

#if NET8_0_OR_GREATER
using System.Collections.Frozen;
#endif

namespace FlexibleEnums;

/// <summary>
/// Converts between enum values and string tokens without depending on a serializer.
/// Parsing and formatting report failure through a return value and an error message
/// instead of an exception.
/// </summary>
/// <typeparam name="TEnum">The enum type.</typeparam>
internal sealed class FlexibleEnumEngine<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>
    where TEnum : struct, Enum
{
    /// <summary>
    /// Message format used when the token to parse is null or empty. Arguments: enum type name.
    /// </summary>
    internal static readonly string NullOrEmptyToken = "Cannot convert null or empty string to {0}.";

    /// <summary>
    /// Message format used when a token matches no member. Arguments: token, enum type name.
    /// </summary>
    internal static readonly string UnableToConvert = "Unable to convert '{0}' to {1}.";

    /// <summary>
    /// Message format used when one part of a flags token matches no member. Arguments: flag token, enum type name.
    /// </summary>
    internal static readonly string UnableToConvertFlag = "Unable to convert flag '{0}' to {1}.";

    /// <summary>
    /// Message format used when a numeric flags value has bits that no member defines. Arguments: value, enum type name.
    /// </summary>
    internal static readonly string UndefinedFlagBits = "Value '{0}' contains undefined bits for flags enum {1}.";

    /// <summary>
    /// Message format used when a numeric value is not a defined member. Arguments: value, enum type name.
    /// </summary>
    internal static readonly string ValueNotDefined = "Value '{0}' is not defined for {1}.";

    /// <summary>
    /// Message format used when an EnumMember value is numeric and numeric values are disallowed. Arguments: value, enum type name, member name.
    /// </summary>
    internal static readonly string NumericEnumMemberNotAllowed = "Numeric EnumMember.Value '{0}' is not allowed for {1}.{2}. Set DisallowNumericEnumMemberValues to false to permit this.";

    /// <summary>
    /// Message format used when two members share a canonical token. Arguments: token, enum type name.
    /// </summary>
    internal static readonly string CanonicalTokenConflict = "Canonical token '{0}' maps to multiple enum values in {1}.";

    /// <summary>
    /// Message format used when an alias matches another member's canonical token. Arguments: alias, enum type name, member name.
    /// </summary>
    internal static readonly string AliasConflictsWithCanonical = "Alias '{0}' for {1}.{2} conflicts with canonical token for a different member.";

    /// <summary>
    /// Message format used when a name, canonical token, or alias maps to more than one member. Arguments: token kind, token, enum type name.
    /// </summary>
    internal static readonly string DuplicateToken = "Duplicate {0} '{1}' maps to multiple enum values in {2}.";

    private static readonly EnumMetadata<TEnum> Metadata = EnumMetadata<TEnum>.Build();
    private static readonly Type UnderlyingType = Enum.GetUnderlyingType(typeof(TEnum));

#if NET9_0_OR_GREATER
    private readonly FrozenDictionary<string, TEnum>.AlternateLookup<ReadOnlySpan<char>> _readLookup;
#endif
#if NET8_0_OR_GREATER
    private readonly FrozenDictionary<string, TEnum> _readMap;
#else
    private readonly Dictionary<string, TEnum> _readMap;
#endif
    private readonly Dictionary<TEnum, string> _writeMap;
    private readonly FlexibleEnumOptions _options;
    private readonly bool _isFlags;
    private readonly string _flagsReadSeparator;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlexibleEnumEngine{TEnum}"/> class.
    /// </summary>
    /// <param name="options">The options that control parsing and formatting.</param>
    /// <param name="nameTransform">
    /// An optional transformation applied to member names that have no
    /// <see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/>, such as a naming policy.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when two members have conflicting aliases or canonical tokens, or when numeric EnumMember
    /// values are disallowed and a member has one.
    /// </exception>
    public FlexibleEnumEngine(FlexibleEnumOptions options, Func<string, string>? nameTransform = null)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _isFlags = options.SupportFlags || typeof(TEnum).IsDefined(typeof(FlagsAttribute), false);
        _flagsReadSeparator = GetFlagsReadSeparator(options.FlagsSeparator);

        var (readMap, writeMap) = BuildMaps(Metadata, options, nameTransform);
        _readMap = readMap;
        _writeMap = writeMap;
#if NET9_0_OR_GREATER
        _readLookup = readMap.GetAlternateLookup<ReadOnlySpan<char>>();
#endif
    }

    /// <summary>
    /// Gets the underlying numeric type of <typeparamref name="TEnum"/>.
    /// </summary>
    public Type EnumUnderlyingType => UnderlyingType;

    /// <summary>
    /// Gets a value indicating whether integer values are accepted when parsing.
    /// </summary>
    public bool AllowIntegerValues => _options.AllowIntegerValues;

    /// <summary>
    /// Attempts to parse a string token into an enum value.
    /// </summary>
    /// <param name="value">The token to parse.</param>
    /// <param name="result">The parsed value when successful.</param>
    /// <param name="error">A description of the failure when unsuccessful.</param>
    /// <returns><c>true</c> if the token was parsed; otherwise <c>false</c>.</returns>
    public bool TryParse(string? value, out TEnum result, out string? error)
    {
        result = default;
        error = null;

        if (string.IsNullOrEmpty(value))
        {
            error = string.Format(NullOrEmptyToken, typeof(TEnum).Name);
            return false;
        }

        if (_readMap.TryGetValue(value!, out result))
            return true;

        if (_isFlags && value!.Contains(_flagsReadSeparator))
            return TryParseFlags(value, out result, out error);

        if (_options.AllowIntegerValues)
        {
            if (TryParseNumericString(value!, out result, out error))
                return true;

            if (error is not null)
                return false;
        }

        error = string.Format(UnableToConvert, value, typeof(TEnum).Name);
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>
    /// Attempts to parse a token into an enum value without allocating a string when the token
    /// matches a member name, alias, or canonical value.
    /// </summary>
    /// <param name="value">The token to parse.</param>
    /// <param name="result">The parsed value when successful.</param>
    /// <param name="error">A description of the failure when unsuccessful.</param>
    /// <returns><c>true</c> if the token was parsed; otherwise <c>false</c>.</returns>
    /// <remarks>
    /// Because flags, numbers, and error messages are parsed from a string, any token other than a
    /// direct match is passed to <see cref="TryParse(string?, out TEnum, out string?)"/>.
    /// </remarks>
    public bool TryParse(ReadOnlySpan<char> value, out TEnum result, out string? error)
    {
        if (_readLookup.TryGetValue(value, out result))
        {
            error = null;
            return true;
        }

        return TryParse(value.ToString(), out result, out error);
    }
#endif

    /// <summary>
    /// Attempts to convert a 64-bit pattern into an enum value.
    /// </summary>
    /// <param name="bits">The numeric value as a 64-bit pattern; signed values must be sign-extended (see <see cref="EnumMetadata{TEnum}.ToBits"/>).</param>
    /// <param name="result">The converted value when successful.</param>
    /// <param name="error">A description of the failure when unsuccessful.</param>
    /// <returns><c>true</c> if the value was converted and passed validation; otherwise <c>false</c>.</returns>
    public bool TryFromNumber(ulong bits, out TEnum result, out string? error)
    {
        result = EnumMetadata<TEnum>.FromBits(bits);
        error = ValidateIntegerValue(result);
        return error is null;
    }

    /// <summary>
    /// Attempts to produce the canonical token for an enum value.
    /// </summary>
    /// <param name="value">The value to format.</param>
    /// <param name="canonical">The canonical token when successful.</param>
    /// <returns><c>true</c> if a canonical representation exists; otherwise <c>false</c>.</returns>
    public bool TryFormat(TEnum value, out string? canonical)
    {
        if (_writeMap.TryGetValue(value, out canonical))
            return true;

        if (_isFlags)
        {
            canonical = DecomposeFlags(value);
            return canonical is not null;
        }

        canonical = null;
        return false;
    }

    private bool TryParseFlags(string value, out TEnum result, out string? error)
    {
        error = null;

        var parts = value.Split(new[] { _flagsReadSeparator }, StringSplitOptions.None);
        var combined = default(TEnum);

        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            if (!_readMap.TryGetValue(trimmed, out var flagValue))
            {
                if (_options.AllowIntegerValues && TryParseNumericString(trimmed, out flagValue, out error))
                {
                    combined = CombineFlags(combined, flagValue);
                    continue;
                }

                error ??= string.Format(UnableToConvertFlag, trimmed, typeof(TEnum).Name);
                result = default;
                return false;
            }

            combined = CombineFlags(combined, flagValue);
        }

        result = combined;
        return true;
    }

    private static string GetFlagsReadSeparator(string separator)
    {
        var trimmed = separator.Trim();
        return trimmed.Length == 0 ? separator : trimmed;
    }

    private static TEnum CombineFlags(TEnum current, TEnum add)
    {
        return EnumMetadata<TEnum>.FromBits(EnumMetadata<TEnum>.ToBits(current) | EnumMetadata<TEnum>.ToBits(add));
    }

    /// <summary>
    /// Parses a numeric string. Returns <c>false</c> with a <c>null</c> error when the text is not a
    /// valid number for the underlying type, and <c>false</c> with an error when it is a number
    /// that fails integer validation.
    /// </summary>
    private bool TryParseNumericString(string value, out TEnum result, out string? error)
    {
        result = default;
        error = null;

        if (!IsStrictIntegerString(value))
            return false;

        try
        {
            var numericValue = Convert.ChangeType(value, UnderlyingType, CultureInfo.InvariantCulture);
            result = (TEnum)Enum.ToObject(typeof(TEnum), numericValue);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (OverflowException)
        {
            return false;
        }

        error = ValidateIntegerValue(result);
        return error is null;
    }

    private string? ValidateIntegerValue(TEnum value)
    {
        if (!_options.RequireDefinedValuesForIntegers)
            return null;

        if (_isFlags)
        {
            if ((EnumMetadata<TEnum>.ToBits(value) & ~Metadata.AllDefinedFlagBits) != 0)
                return string.Format(UndefinedFlagBits, value, typeof(TEnum).Name);
        }
        else if (!_writeMap.ContainsKey(value))
        {
            return string.Format(ValueNotDefined, value, typeof(TEnum).Name);
        }

        return null;
    }

    private string? DecomposeFlags(TEnum value)
    {
        var remaining = EnumMetadata<TEnum>.ToBits(value);

        // A zero value with a zero-valued member was already found in the write map by TryFormat.
        if (remaining == 0)
            return _options.AllowIntegerValues ? "0" : null;

        var parts = new List<string>();

        foreach (var (flagValue, canonical) in Metadata.FlagValuesDescending)
        {
            if (flagValue == 0)
                continue;

            if ((remaining & flagValue) == flagValue)
            {
                parts.Add(GetCanonicalForFlag(flagValue, canonical));
                remaining &= ~flagValue;
            }
        }

        parts.Reverse();

        if (remaining != 0)
        {
            if (_options.AllowIntegerValues)
            {
                parts.Add(remaining.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                return null;
            }
        }

        return string.Join(_options.FlagsSeparator, parts);
    }

    private string GetCanonicalForFlag(ulong flagValue, string metadataCanonical)
    {
        var enumValue = EnumMetadata<TEnum>.FromBits(flagValue);
        if (_writeMap.TryGetValue(enumValue, out var canonical))
            return canonical;
        return metadataCanonical;
    }

    private static bool IsStrictIntegerString(string value)
    {
        if (string.IsNullOrEmpty(value))
            return false;

        var startIndex = 0;
        if (value[0] == '-')
        {
            if (value.Length == 1)
                return false;
            startIndex = 1;
        }

        for (var i = startIndex; i < value.Length; i++)
        {
            if (value[i] < '0' || value[i] > '9')
                return false;
        }

        return true;
    }

#if NET8_0_OR_GREATER
    private static (FrozenDictionary<string, TEnum> ReadMap, Dictionary<TEnum, string> WriteMap) BuildMaps(
        EnumMetadata<TEnum> metadata,
        FlexibleEnumOptions options,
        Func<string, string>? nameTransform)
#else
    private static (Dictionary<string, TEnum> ReadMap, Dictionary<TEnum, string> WriteMap) BuildMaps(
        EnumMetadata<TEnum> metadata,
        FlexibleEnumOptions options,
        Func<string, string>? nameTransform)
#endif
    {
        var readMap = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);
        var writeMap = new Dictionary<TEnum, string>();
        var canonicalTokens = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);

        foreach (var member in metadata.Members)
        {
            var canonical = GetCanonicalToken(member, nameTransform);
            ValidateNumericEnumMemberValue(member, options);
            RegisterCanonicalToken(canonicalTokens, canonical, member.Value);
            EnsureWriteMapEntry(writeMap, member.Value, canonical);
            AddMemberReadMappings(readMap, canonicalTokens, member, canonical);
        }

#if NET8_0_OR_GREATER
        return (readMap.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase), writeMap);
#else
        return (readMap, writeMap);
#endif
    }

    private static void ValidateNumericEnumMemberValue(
        EnumMemberMetadata<TEnum> member,
        FlexibleEnumOptions options)
    {
        if (!options.DisallowNumericEnumMemberValues ||
            member.EnumMemberValue is null ||
            !IsStrictIntegerString(member.EnumMemberValue))
        {
            return;
        }

        throw new InvalidOperationException(
            string.Format(NumericEnumMemberNotAllowed, member.EnumMemberValue, typeof(TEnum).Name, member.Name));
    }

    private static void RegisterCanonicalToken(
        Dictionary<string, TEnum> canonicalTokens,
        string canonical,
        TEnum value)
    {
        if (canonicalTokens.TryGetValue(canonical, out var existingCanonical))
        {
            if (!EqualityComparer<TEnum>.Default.Equals(existingCanonical, value))
            {
                throw new InvalidOperationException(
                    string.Format(CanonicalTokenConflict, canonical, typeof(TEnum).Name));
            }
        }
        else
        {
            canonicalTokens[canonical] = value;
        }
    }

    private static void EnsureWriteMapEntry(Dictionary<TEnum, string> writeMap, TEnum value, string canonical)
    {
        if (!writeMap.ContainsKey(value))
        {
            writeMap[value] = canonical;
        }
    }

    private static void AddMemberReadMappings(
        Dictionary<string, TEnum> readMap,
        Dictionary<string, TEnum> canonicalTokens,
        EnumMemberMetadata<TEnum> member,
        string canonical)
    {
        AddToReadMap(readMap, member.Name, member.Value, "enum member name");
        AddToReadMap(readMap, canonical, member.Value, "canonical token");

        foreach (var alias in member.Aliases)
        {
            if (canonicalTokens.TryGetValue(alias, out var canonicalOwner) &&
                !EqualityComparer<TEnum>.Default.Equals(canonicalOwner, member.Value))
            {
                throw new InvalidOperationException(
                    string.Format(AliasConflictsWithCanonical, alias, typeof(TEnum).Name, member.Name));
            }

            AddToReadMap(readMap, alias, member.Value, "alias");
        }
    }

    private static void AddToReadMap(
        Dictionary<string, TEnum> readMap,
        string key,
        TEnum value,
        string tokenType)
    {
        if (readMap.TryGetValue(key, out var existing))
        {
            if (!EqualityComparer<TEnum>.Default.Equals(existing, value))
            {
                throw new InvalidOperationException(
                    string.Format(DuplicateToken, tokenType, key, typeof(TEnum).Name));
            }
        }
        else
        {
            readMap[key] = value;
        }
    }

    private static string GetCanonicalToken(EnumMemberMetadata<TEnum> member, Func<string, string>? nameTransform)
    {
        if (!string.IsNullOrEmpty(member.EnumMemberValue))
            return member.EnumMemberValue!;

        if (nameTransform is not null)
            return nameTransform(member.Name);

        return member.Name;
    }
}
