using System.Diagnostics.CodeAnalysis;

namespace FlexibleEnums;

/// <summary>
/// Specifies an alternative string value that can be used during deserialization.
/// </summary>
/// <remarks>
/// This attribute can be applied multiple times to a single enum field to define
/// multiple aliases. Alias matching is case-insensitive.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
[ExcludeFromCodeCoverage]
public sealed class EnumAliasAttribute : Attribute
{
    /// <summary>
    /// Gets the alias value.
    /// </summary>
    public string Alias { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumAliasAttribute"/> class.
    /// </summary>
    /// <param name="alias">The alias value to associate with the enum field.</param>
    public EnumAliasAttribute(string alias) => Alias = alias;
}
