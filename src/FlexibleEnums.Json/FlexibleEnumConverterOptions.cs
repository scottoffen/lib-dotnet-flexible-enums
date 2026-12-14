using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FlexibleEnums.Json;

/// <summary>
/// Configuration options for <see cref="FlexibleEnumConverter{TEnum}"/>.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class FlexibleEnumConverterOptions : FlexibleEnumOptions
{
    /// <summary>
    /// Gets or sets the naming policy to apply to enum member names when no
    /// <see cref="System.Runtime.Serialization.EnumMemberAttribute.Value"/> is specified.
    /// When <c>null</c> (default), the enum member name is used as-is.
    /// </summary>
    public JsonNamingPolicy? NamingPolicy { get; set; }
}
