namespace FlexibleEnums;

/// <summary>
/// Metadata for a single enum member, including its name, value, aliases, and canonical serialization value.
/// </summary>
/// <typeparam name="TEnum">The enum type.</typeparam>
internal sealed class EnumMemberMetadata<TEnum>
    where TEnum : struct, Enum
{
    /// <summary>
    /// Gets the field name of the enum member.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the enum value.
    /// </summary>
    public TEnum Value { get; }

    /// <summary>
    /// Gets the list of alias strings defined via <see cref="EnumAliasAttribute"/>.
    /// </summary>
    public List<string> Aliases { get; }

    /// <summary>
    /// Gets the canonical serialization value from <see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/>,
    /// or <c>null</c> if not specified.
    /// </summary>
    public string? EnumMemberValue { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumMemberMetadata{TEnum}"/> class.
    /// </summary>
    public EnumMemberMetadata(
        string name,
        TEnum value,
        List<string> aliases,
        string? enumMemberValue)
    {
        Name = name;
        Value = value;
        Aliases = aliases;
        EnumMemberValue = enumMemberValue;
    }
}
