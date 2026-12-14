namespace FlexibleEnums.Tests;

public class FlexibleEnumOptionsTests
{
    [Fact]
    public void Defaults_AreConservative_WhenNothingIsConfigured()
    {
        var actual = new FlexibleEnumOptions();

        actual.ShouldSatisfyAllConditions(
            () => actual.AllowIntegerValues.ShouldBeFalse(),
            () => actual.RequireDefinedValuesForIntegers.ShouldBeTrue(),
            () => actual.DisallowNumericEnumMemberValues.ShouldBeTrue(),
            () => actual.SupportFlags.ShouldBeFalse(),
            () => actual.FlagsSeparator.ShouldBe(", "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void FlagsSeparator_RevertsToDefault_WhenSetToNullOrEmpty(string? value)
    {
        var options = new FlexibleEnumOptions { FlagsSeparator = Guid.NewGuid().ToString() };

        options.FlagsSeparator = value!;

        options.FlagsSeparator.ShouldBe(", ");
    }

    [Fact]
    public void FlagsSeparator_ReturnsAssignedValue_WhenSetToNonEmptyString()
    {
        var expected = Guid.NewGuid().ToString();

        var options = new FlexibleEnumOptions { FlagsSeparator = expected };

        options.FlagsSeparator.ShouldBe(expected);
    }
}
