namespace FlexibleEnums.Tests;

public class EnumMetadataTests
{
    [Fact]
    public void Build_ReturnsOneMemberPerField_WithNameAndValue()
    {
        var actual = EnumMetadata<Comparison>.Build();

        actual.Members.Count.ShouldBe(3);

        var member = actual.Members.Single(m => m.Name == nameof(Comparison.NotEqual));
        member.ShouldSatisfyAllConditions(
            () => member.Value.ShouldBe(Comparison.NotEqual),
            () => member.Aliases.ShouldBe(new[] { "neq" }),
            () => member.EnumMemberValue.ShouldBeNull());
    }

    [Fact]
    public void Build_ReturnsAllAliasesAndEnumMemberValue_WhenAttributesArePresent()
    {
        var actual = EnumMetadata<Comparison>.Build();

        var member = actual.Members.Single(m => m.Name == nameof(Comparison.Equal));
        member.ShouldSatisfyAllConditions(
            () => member.Aliases.ShouldBe(new[] { "eq", "same" }, ignoreOrder: true),
            () => member.EnumMemberValue.ShouldBe("equal_to"));
    }

    [Fact]
    public void Build_ReturnsEmptyAliases_WhenNoAliasAttributesArePresent()
    {
        var actual = EnumMetadata<Comparison>.Build();

        var member = actual.Members.Single(m => m.Name == nameof(Comparison.Greater));
        member.Aliases.ShouldBeEmpty();
    }

    [Fact]
    public void Build_OrsAllDefinedValues_ForSignedUnderlyingType()
    {
        var actual = EnumMetadata<Permissions>.Build();

        actual.AllDefinedFlagBits.ShouldBe(7UL);
    }

    [Fact]
    public void Build_SortsFlagValuesDescending_ForSignedUnderlyingType()
    {
        var actual = EnumMetadata<Permissions>.Build();

        actual.ShouldSatisfyAllConditions(
            () => actual.FlagValuesDescending.Select(f => f.Value).ShouldBe(new[] { 4UL, 2UL, 1UL, 0UL }),
            () => actual.FlagValuesDescending.Select(f => f.Name).ShouldBe(new[] { "Execute", "Write", "Read", "None" }));
    }

    [Fact]
    public void Build_SortsUnsignedValuesNumerically_ForUlongUnderlyingType()
    {
        var actual = EnumMetadata<BigFlags>.Build();

        actual.ShouldSatisfyAllConditions(
            () => actual.AllDefinedFlagBits.ShouldBe(0x8000000000000001UL),
            () => actual.FlagValuesDescending.Select(f => f.Value).ShouldBe(new[] { 0x8000000000000000UL, 1UL, 0UL }));
    }

    [Fact]
    public void Build_SortsNegativeValuesLast_ForSignedUnderlyingType()
    {
        var actual = EnumMetadata<NegativeFlags>.Build();

        actual.FlagValuesDescending.Select(f => f.Name).ShouldBe(new[] { "Positive", "Negative" });
    }

    [Fact]
    public void ToBits_SignExtendsNegativeValues_ForSignedUnderlyingType()
    {
        var actual = EnumMetadata<NegativeFlags>.ToBits(NegativeFlags.Negative);

        actual.ShouldBe(ulong.MaxValue - 1);
    }

    [Fact]
    public void FromBits_ReturnsOriginalValue_ForRoundTrippedBits()
    {
        var actual = EnumMetadata<NegativeFlags>.FromBits(EnumMetadata<NegativeFlags>.ToBits(NegativeFlags.Negative));

        actual.ShouldBe(NegativeFlags.Negative);
    }
}
