using System.Diagnostics.CodeAnalysis;

namespace FlexibleEnums;

/// <summary>
/// Serializer-neutral configuration options shared by all FlexibleEnums serializer integrations.
/// </summary>
/// <remarks>
/// Serializer packages derive from this class to add settings that only make sense for that serializer.
/// </remarks>
[ExcludeFromCodeCoverage]
public class FlexibleEnumOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether integer values are allowed during deserialization.
    /// When <c>false</c> (default), numeric tokens and numeric strings are rejected.
    /// </summary>
    public bool AllowIntegerValues { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether integer values must correspond to defined enum members.
    /// When <c>true</c> (default), undefined integer values are rejected.
    /// For flags enums, this validates that no undefined bits are set.
    /// Only applies when <see cref="AllowIntegerValues"/> is <c>true</c>.
    /// </summary>
    public bool RequireDefinedValuesForIntegers { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether a <see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/>
    /// that is a numeric string causes an <see cref="InvalidOperationException"/> when conversion is set up for the enum type.
    /// When <c>true</c> (default), numeric <c>EnumMember</c> values are disallowed.
    /// </summary>
    public bool DisallowNumericEnumMemberValues { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether flags enum support is enabled.
    /// When <c>true</c>, combined flag values can be deserialized from separator-delimited strings
    /// and serialized as separator-joined canonical tokens.
    /// When <c>false</c> (default), flags support is determined by the presence of <see cref="FlagsAttribute"/>.
    /// </summary>
    public bool SupportFlags { get; set; }

    private const string DefaultFlagsSeparator = ", ";
    private string _flagsSeparator = DefaultFlagsSeparator;

    /// <summary>
    /// Gets or sets the separator used for flags enum values.
    /// Defaults to <c>", "</c>. If set to null or empty, reverts to the default.
    /// </summary>
    /// <remarks>
    /// The separator is written between the tokens of a flags value. A flags value is read by splitting it
    /// at the separator without its leading and trailing whitespace, and trimming each part, so <c>"Read,Write"</c>
    /// and <c>"Read, Write"</c> are read in the same way. A separator that consists only of whitespace is
    /// used as it is.
    /// </remarks>
    public string FlagsSeparator
    {
        get => _flagsSeparator;
        set => _flagsSeparator = string.IsNullOrEmpty(value) ? DefaultFlagsSeparator : value;
    }
}
