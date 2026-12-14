using System.Runtime.Serialization;

namespace FlexibleEnums.Tests;

public enum Comparison
{
    [EnumAlias("eq")]
    [EnumAlias("same")]
    [EnumMember(Value = "equal_to")]
    Equal = 1,

    [EnumAlias("neq")]
    NotEqual = 2,

    Greater = 3
}

public enum Colors
{
    Red = 1,
    Green = 2,
    Blue = 4
}

public enum ByteValue : byte
{
    Low = 1,
    High = 2
}

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,

    [EnumMember(Value = "exec")]
    Execute = 4
}

[Flags]
public enum NoZeroFlags
{
    First = 1,
    Second = 2
}

[Flags]
public enum BigFlags : ulong
{
    None = 0,
    Low = 1,
    High = 0x8000000000000000
}

[Flags]
public enum NoZeroUnsignedFlags : ulong
{
    First = 1,
    Second = 2
}

[Flags]
public enum NegativeFlags
{
    Positive = 1,
    Negative = -2
}

public enum DuplicateAlias
{
    [EnumAlias("dup")]
    First,

    [EnumAlias("dup")]
    Second
}

public enum AliasConflictsWithCanonical
{
    First,

    [EnumAlias("first")]
    Second
}

public enum CanonicalConflict
{
    [EnumMember(Value = "same")]
    First,

    [EnumMember(Value = "SAME")]
    Second
}

public enum NumericEnumMember
{
    [EnumMember(Value = "1")]
    One
}
