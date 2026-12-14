#if !NET5_0_OR_GREATER
namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// Specifies the kinds of members that must be preserved on a type for reflection to work after trimming.
    /// Only the values this library uses are declared; the numeric values match the framework's.
    /// </summary>
    [Flags]
    internal enum DynamicallyAccessedMemberTypes
    {
        /// <summary>
        /// Specifies no members.
        /// </summary>
        None = 0,

        /// <summary>
        /// Specifies all public fields.
        /// </summary>
        PublicFields = 0x20
    }

    /// <summary>
    /// Indicates that a type parameter, parameter, or member requires its members to be preserved for reflection.
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Field | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter |
        AttributeTargets.Parameter | AttributeTargets.Property | AttributeTargets.Method |
        AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Struct,
        Inherited = false)]
    internal sealed class DynamicallyAccessedMembersAttribute : Attribute
    {
        /// <summary>
        /// Gets the kinds of members that must be preserved.
        /// </summary>
        public DynamicallyAccessedMemberTypes MemberTypes { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicallyAccessedMembersAttribute"/> class.
        /// </summary>
        /// <param name="memberTypes">The kinds of members that must be preserved.</param>
        public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes)
        {
            MemberTypes = memberTypes;
        }
    }

    /// <summary>
    /// Indicates that a member is not safe to use when code may be trimmed.
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Class,
        Inherited = false)]
    internal sealed class RequiresUnreferencedCodeAttribute : Attribute
    {
        /// <summary>
        /// Gets the message that explains the requirement.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Gets or sets a URL with more information about the requirement.
        /// </summary>
        public string? Url { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RequiresUnreferencedCodeAttribute"/> class.
        /// </summary>
        /// <param name="message">The message that explains the requirement.</param>
        public RequiresUnreferencedCodeAttribute(string message)
        {
            Message = message;
        }
    }

    /// <summary>
    /// Suppresses a code analysis diagnostic, with a justification, in places where the analyzer cannot determine that the code is safe.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
    internal sealed class UnconditionalSuppressMessageAttribute : Attribute
    {
        /// <summary>
        /// Gets the category of the diagnostic.
        /// </summary>
        public string Category { get; }

        /// <summary>
        /// Gets the identifier of the diagnostic.
        /// </summary>
        public string CheckId { get; }

        /// <summary>
        /// Gets or sets the reason the diagnostic is suppressed.
        /// </summary>
        public string? Justification { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnconditionalSuppressMessageAttribute"/> class.
        /// </summary>
        /// <param name="category">The category of the diagnostic.</param>
        /// <param name="checkId">The identifier of the diagnostic.</param>
        public UnconditionalSuppressMessageAttribute(string category, string checkId)
        {
            Category = category;
            CheckId = checkId;
        }
    }
}
#endif

#if !NET7_0_OR_GREATER
namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// Indicates that a member requires code that may not be available under ahead-of-time compilation.
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Class,
        Inherited = false)]
    internal sealed class RequiresDynamicCodeAttribute : Attribute
    {
        /// <summary>
        /// Gets the message that explains the requirement.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Gets or sets a URL with more information about the requirement.
        /// </summary>
        public string? Url { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RequiresDynamicCodeAttribute"/> class.
        /// </summary>
        /// <param name="message">The message that explains the requirement.</param>
        public RequiresDynamicCodeAttribute(string message)
        {
            Message = message;
        }
    }
}
#endif
