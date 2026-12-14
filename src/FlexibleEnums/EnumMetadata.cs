using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace FlexibleEnums;

/// <summary>
/// Describes the members of an enum type: names, values, aliases, <see cref="System.Runtime.Serialization.EnumMemberAttribute"/>
/// values, and the bit patterns of the defined values. Built with reflection.
/// </summary>
/// <typeparam name="TEnum">The enum type.</typeparam>
internal sealed class EnumMetadata<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>
    where TEnum : struct, Enum
{
    private static readonly Type UnderlyingType = Enum.GetUnderlyingType(typeof(TEnum));
    private static readonly bool IsUnsignedUnderlying = UnderlyingType == typeof(ulong);
    private static readonly TypeCode UnderlyingTypeCode = Type.GetTypeCode(UnderlyingType);

    /// <summary>
    /// Gets the list of metadata for each enum member.
    /// </summary>
    public List<EnumMemberMetadata<TEnum>> Members { get; }

    /// <summary>
    /// Gets the bitwise OR of the 64-bit patterns of all defined values (see <see cref="ToBits"/>).
    /// </summary>
    public ulong AllDefinedFlagBits { get; }

    /// <summary>
    /// Gets the 64-bit patterns of the defined values (see <see cref="ToBits"/>) with their member names,
    /// sorted from highest to lowest by the enum's numeric order, so negative values of a signed enum sort last.
    /// </summary>
    public List<(ulong Value, string Name)> FlagValuesDescending { get; }

    private EnumMetadata(
        List<EnumMemberMetadata<TEnum>> members,
        ulong allDefinedFlagBits,
        List<(ulong Value, string Name)> flagValuesDescending)
    {
        Members = members;
        AllDefinedFlagBits = allDefinedFlagBits;
        FlagValuesDescending = flagValuesDescending;
    }

    /// <summary>
    /// Builds the metadata for the enum type using reflection.
    /// </summary>
    /// <returns>The built metadata instance.</returns>
    public static EnumMetadata<TEnum> Build()
    {
        var members = new List<EnumMemberMetadata<TEnum>>();
        ulong allBits = 0;
        var flagValues = new List<(ulong Value, string Name)>();

        foreach (var field in typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var value = (TEnum)field.GetValue(null)!;
            var bits = ToBits(value);

            var aliases = field.GetCustomAttributes<EnumAliasAttribute>()
                .Select(a => a.Alias)
                .ToList();

            var enumMemberAttr = field.GetCustomAttribute<EnumMemberAttribute>();
            var enumMemberValue = enumMemberAttr?.Value;

            members.Add(new EnumMemberMetadata<TEnum>(
                field.Name,
                value,
                aliases,
                enumMemberValue));

            allBits |= bits;
            flagValues.Add((bits, field.Name));
        }

        flagValues.Sort((a, b) => IsUnsignedUnderlying
            ? b.Value.CompareTo(a.Value)
            : unchecked((long)b.Value).CompareTo(unchecked((long)a.Value)));

        return new EnumMetadata<TEnum>(members, allBits, flagValues);
    }

    /// <summary>
    /// Converts an enum value to a 64-bit pattern. Values of signed underlying types are sign-extended,
    /// so a negative value has its high bits set.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns>The 64-bit pattern.</returns>
    public static ulong ToBits(TEnum value)
    {
        switch (UnderlyingTypeCode)
        {
            case TypeCode.SByte:
                return unchecked((ulong)Unsafe.As<TEnum, sbyte>(ref value));
            case TypeCode.Byte:
                return Unsafe.As<TEnum, byte>(ref value);
            case TypeCode.Int16:
                return unchecked((ulong)Unsafe.As<TEnum, short>(ref value));
            case TypeCode.UInt16:
                return Unsafe.As<TEnum, ushort>(ref value);
            case TypeCode.Int32:
                return unchecked((ulong)Unsafe.As<TEnum, int>(ref value));
            case TypeCode.UInt32:
                return Unsafe.As<TEnum, uint>(ref value);
            case TypeCode.Int64:
                return unchecked((ulong)Unsafe.As<TEnum, long>(ref value));
            default:
                return Unsafe.As<TEnum, ulong>(ref value);
        }
    }

    /// <summary>
    /// Converts a 64-bit pattern (see <see cref="ToBits"/>) back to an enum value.
    /// </summary>
    /// <param name="bits">The 64-bit pattern.</param>
    /// <returns>The enum value.</returns>
    public static TEnum FromBits(ulong bits)
    {
        var result = default(TEnum);

        switch (UnderlyingTypeCode)
        {
            case TypeCode.SByte:
                Unsafe.As<TEnum, sbyte>(ref result) = unchecked((sbyte)bits);
                break;
            case TypeCode.Byte:
                Unsafe.As<TEnum, byte>(ref result) = unchecked((byte)bits);
                break;
            case TypeCode.Int16:
                Unsafe.As<TEnum, short>(ref result) = unchecked((short)bits);
                break;
            case TypeCode.UInt16:
                Unsafe.As<TEnum, ushort>(ref result) = unchecked((ushort)bits);
                break;
            case TypeCode.Int32:
                Unsafe.As<TEnum, int>(ref result) = unchecked((int)bits);
                break;
            case TypeCode.UInt32:
                Unsafe.As<TEnum, uint>(ref result) = unchecked((uint)bits);
                break;
            case TypeCode.Int64:
                Unsafe.As<TEnum, long>(ref result) = unchecked((long)bits);
                break;
            default:
                Unsafe.As<TEnum, ulong>(ref result) = bits;
                break;
        }

        return result;
    }
}
