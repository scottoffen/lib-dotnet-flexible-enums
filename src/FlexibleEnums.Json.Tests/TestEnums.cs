using System.Runtime.Serialization;

namespace FlexibleEnums.Json.Tests;

public enum Comparison
{
    [EnumAlias("eq")]
    [EnumMember(Value = "equal_to")]
    Equal = 1,

    NotEqual = 2
}

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2
}

public enum DuplicateAlias
{
    [EnumAlias("dup")]
    First,

    [EnumAlias("dup")]
    Second
}

public enum SByteEnum : sbyte
{
    MinusOne = -1,
    One = 1
}

public enum ByteEnum : byte
{
    One = 1
}

public enum ShortEnum : short
{
    One = 1
}

public enum UShortEnum : ushort
{
    One = 1
}

public enum IntEnum
{
    One = 1
}

public enum UIntEnum : uint
{
    One = 1
}

public enum LongEnum : long
{
    One = 1
}

public enum ULongEnum : ulong
{
    One = 1
}
