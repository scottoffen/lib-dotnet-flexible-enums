using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FlexibleEnums.Benchmarks;

[Flags]
public enum PermissionsEnum
{
    Read = 1,
    Write = 2,
    Execute = 4,
    Delete = 8,
    Create = 16,
    Share = 32,
    Admin = 64,
    Audit = 128
}

public enum PriorityEnum
{
    Low = 1,
    Medium = 2,
    High = 3
}

/// <summary>
/// Every value has an alias and a canonical value. The canonical value is declared for both
/// <see cref="EnumMemberAttribute"/> and <see cref="JsonStringEnumMemberNameAttribute"/>, so each
/// converter reads and writes the same token.
/// </summary>
public enum ComparisonEnum
{
    [EnumAlias("eq")]
    [EnumMember(Value = "equal_to")]
    [JsonStringEnumMemberName("equal_to")]
    Equal = 1,

    [EnumAlias("neq")]
    [EnumMember(Value = "not_equal_to")]
    [JsonStringEnumMemberName("not_equal_to")]
    NotEqual = 2,

    [EnumAlias("gt")]
    [EnumMember(Value = "greater_than")]
    [JsonStringEnumMemberName("greater_than")]
    GreaterThan = 3,

    [EnumAlias("lt")]
    [EnumMember(Value = "less_than")]
    [JsonStringEnumMemberName("less_than")]
    LessThan = 4
}
