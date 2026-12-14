namespace FlexibleEnums.Tests;

public class FlexibleEnumEngineTests
{
    public class Constructor : FlexibleEnumEngineTests
    {
        [Fact]
        public void Throws_WhenOptionsIsNull()
        {
            var exception = Should.Throw<ArgumentNullException>(() => new FlexibleEnumEngine<Comparison>(null!));

            exception.ParamName.ShouldBe("options");
        }

        [Fact]
        public void Throws_WhenTwoMembersShareAnAlias()
        {
            var exception = Should.Throw<InvalidOperationException>(
                () => new FlexibleEnumEngine<DuplicateAlias>(new FlexibleEnumOptions()));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<DuplicateAlias>.DuplicateToken, "alias", "dup", nameof(DuplicateAlias)));
        }

        [Fact]
        public void Throws_WhenAliasMatchesCanonicalTokenOfAnotherMember()
        {
            var exception = Should.Throw<InvalidOperationException>(
                () => new FlexibleEnumEngine<AliasConflictsWithCanonical>(new FlexibleEnumOptions()));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<AliasConflictsWithCanonical>.AliasConflictsWithCanonical,
                "first",
                nameof(AliasConflictsWithCanonical),
                nameof(AliasConflictsWithCanonical.Second)));
        }

        [Fact]
        public void Throws_WhenTwoMembersShareACanonicalToken()
        {
            var exception = Should.Throw<InvalidOperationException>(
                () => new FlexibleEnumEngine<CanonicalConflict>(new FlexibleEnumOptions()));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<CanonicalConflict>.CanonicalTokenConflict, "SAME", nameof(CanonicalConflict)));
        }

        [Fact]
        public void Throws_WhenEnumMemberValueIsNumericAndDisallowed()
        {
            var exception = Should.Throw<InvalidOperationException>(
                () => new FlexibleEnumEngine<NumericEnumMember>(new FlexibleEnumOptions()));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<NumericEnumMember>.NumericEnumMemberNotAllowed,
                "1",
                nameof(NumericEnumMember),
                nameof(NumericEnumMember.One)));
        }

        [Fact]
        public void DoesNotThrow_WhenEnumMemberValueIsNumericAndAllowed()
        {
            var options = new FlexibleEnumOptions { DisallowNumericEnumMemberValues = false };

            Should.NotThrow(() => new FlexibleEnumEngine<NumericEnumMember>(options));
        }
    }

    public class TryParse : FlexibleEnumEngineTests
    {
        [Theory]
        [InlineData("Equal")]
        [InlineData("EQUAL")]
        [InlineData("equal_to")]
        [InlineData("EQUAL_TO")]
        [InlineData("eq")]
        [InlineData("SAME")]
        public void ReturnsTrue_WhenTokenIsNameAliasOrCanonicalValueInAnyCase(string token)
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(token, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Comparison.Equal);
        }

        [Theory]
        [InlineData("Equal")]
        [InlineData("EQUAL")]
        [InlineData("equal_to")]
        [InlineData("eq")]
        [InlineData("SAME")]
        public void ReturnsTrue_WhenSpanIsNameAliasOrCanonicalValueInAnyCase(string token)
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(token.AsSpan(), out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Comparison.Equal);
        }

        [Fact]
        public void ReturnsCombinedValue_WhenSpanIsFlagsToken()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryParse("Read, write".AsSpan(), out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Fact]
        public void ReturnsValue_WhenSpanIsNumericAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse("2".AsSpan(), out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Comparison.NotEqual);
        }

        [Fact]
        public void ReturnsFalse_WhenSpanIsUnknown()
        {
            var token = Guid.NewGuid().ToString();
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(token.AsSpan(), out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsFalse_WhenSpanIsEmpty()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(ReadOnlySpan<char>.Empty, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.NullOrEmptyToken, nameof(Comparison)));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ReturnsFalse_WhenTokenIsNullOrEmpty(string? token)
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(token, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.NullOrEmptyToken, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsFalse_WhenTokenIsUnknown()
        {
            var token = Guid.NewGuid().ToString();
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse(token, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsFalse_WhenTokenIsNumericAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryParse("2", out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.UnableToConvert, "2", nameof(Comparison)));
        }

        [Fact]
        public void ReturnsValue_WhenTokenIsNumericAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse("2", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Comparison.NotEqual);
        }

        [Fact]
        public void ReturnsFalse_WhenNumericTokenIsUndefinedAndDefinedValuesAreRequired()
        {
            var number = Random.Shared.Next(100, 1000);
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse(number.ToString(), out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.ValueNotDefined, number, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsUndefinedValue_WhenNumericTokenIsUndefinedAndDefinedValuesAreNotRequired()
        {
            var number = Random.Shared.Next(100, 1000);
            var options = new FlexibleEnumOptions { AllowIntegerValues = true, RequireDefinedValuesForIntegers = false };
            var engine = new FlexibleEnumEngine<Comparison>(options);

            var success = engine.TryParse(number.ToString(), out var actual, out var error);

            success.ShouldBeTrue(error);
            ((int)actual).ShouldBe(number);
        }

        [Theory]
        [InlineData("300")]
        [InlineData("-1")]
        public void ReturnsFalse_WhenNumericTokenOverflowsUnderlyingType(string token)
        {
            var engine = new FlexibleEnumEngine<ByteValue>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse(token, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<ByteValue>.UnableToConvert, token, nameof(ByteValue)));
        }

        [Theory]
        [InlineData("1.5")]
        [InlineData("-")]
        [InlineData("1e2")]
        [InlineData("\u0663")]
        public void ReturnsFalse_WhenTokenIsNotAStrictInteger(string token)
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse(token, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Theory]
        [InlineData("Read,Write")]
        [InlineData(" read , WRITE ")]
        [InlineData("Read,,Write")]
        public void ReturnsCombinedValue_WhenFlagsTokenContainsSeparator(string token)
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryParse(token, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Theory]
        [InlineData("Read, Write")]
        [InlineData("Read,Write")]
        public void ReturnsCombinedValue_WhenFlagsTokenUsesDefaultSeparatorWithOrWithoutSpace(string token)
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryParse(token, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Theory]
        [InlineData("Read|Write")]
        [InlineData("Read | Write")]
        [InlineData("Read |Write")]
        public void ReturnsCombinedValue_WhenFlagsSeparatorHasSurroundingSpaces(string token)
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = " | " });

            var success = engine.TryParse(token, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Fact]
        public void ReturnsCombinedValue_WhenFlagsSeparatorIsWhitespaceOnly()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = " " });

            var success = engine.TryParse("Read Write", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Fact]
        public void ReturnsCombinedValue_WhenFlagsTokenUsesCustomSeparator()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = "|" });

            var success = engine.TryParse("Read|exec", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Execute);
        }

        [Fact]
        public void ReturnsCombinedValue_WhenFlagsUseUnsignedUnderlyingType()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions());

            var success = engine.TryParse("Low,High", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(BigFlags.Low | BigFlags.High);
        }

        [Fact]
        public void ReturnsCombinedValue_WhenSupportFlagsIsEnabledWithoutFlagsAttribute()
        {
            var engine = new FlexibleEnumEngine<Colors>(new FlexibleEnumOptions { SupportFlags = true });

            var success = engine.TryParse("Red,Blue", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Colors.Red | Colors.Blue);
        }

        [Fact]
        public void ReturnsFalse_WhenTokenContainsSeparatorButEnumIsNotFlags()
        {
            var engine = new FlexibleEnumEngine<Colors>(new FlexibleEnumOptions());

            var success = engine.TryParse("Red,Blue", out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Colors>.UnableToConvert, "Red,Blue", nameof(Colors)));
        }

        [Fact]
        public void ReturnsFalse_WhenAFlagPartIsUnknown()
        {
            var part = Guid.NewGuid().ToString();
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryParse($"Read,{part}", out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Permissions>.UnableToConvertFlag, part, nameof(Permissions)));
        }

        [Fact]
        public void ReturnsCombinedValue_WhenAFlagPartIsNumericAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse("Read,4", out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Execute);
        }

        [Fact]
        public void ReturnsFalse_WhenAFlagPartIsNumericWithUndefinedBits()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryParse("Read,8", out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(
                FlexibleEnumEngine<Permissions>.UndefinedFlagBits, (Permissions)8, nameof(Permissions)));
        }

        [Fact]
        public void ReturnsFalse_WhenAFlagPartIsNumericAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryParse("Read,4", out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Permissions>.UnableToConvertFlag, "4", nameof(Permissions)));
        }
    }

    public class TryFromNumber : FlexibleEnumEngineTests
    {
        [Fact]
        public void ReturnsTrue_WhenValueIsDefined()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber(2UL, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Comparison.NotEqual);
        }

        [Fact]
        public void ReturnsFalse_WhenValueIsUndefinedAndDefinedValuesAreRequired()
        {
            var number = Random.Shared.Next(100, 1000);
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber((ulong)number, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(FlexibleEnumEngine<Comparison>.ValueNotDefined, number, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsTrue_WhenValueIsUndefinedAndDefinedValuesAreNotRequired()
        {
            var number = Random.Shared.Next(100, 1000);
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions { RequireDefinedValuesForIntegers = false });

            var success = engine.TryFromNumber((ulong)number, out var actual, out var error);

            success.ShouldBeTrue(error);
            ((int)actual).ShouldBe(number);
        }

        [Fact]
        public void ReturnsTrue_WhenFlagsValueUsesOnlyDefinedBits()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber(3UL, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Fact]
        public void ReturnsFalse_WhenFlagsValueHasUndefinedBits()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber(9UL, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(
                FlexibleEnumEngine<Permissions>.UndefinedFlagBits, (Permissions)9, nameof(Permissions)));
        }

        [Fact]
        public void ReturnsTrue_WhenUnsignedFlagsValueUsesOnlyDefinedBits()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber(0x8000000000000001UL, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(BigFlags.Low | BigFlags.High);
        }

        [Fact]
        public void ReturnsFalse_WhenUnsignedFlagsValueHasUndefinedBits()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions());

            var success = engine.TryFromNumber(2UL, out _, out var error);

            success.ShouldBeFalse();
            error.ShouldBe(string.Format(
                FlexibleEnumEngine<BigFlags>.UndefinedFlagBits, (BigFlags)2, nameof(BigFlags)));
        }
    }

    public class TryFormat : FlexibleEnumEngineTests
    {
        [Theory]
        [InlineData(Comparison.Equal, "equal_to")]
        [InlineData(Comparison.NotEqual, "NotEqual")]
        [InlineData(Comparison.Greater, "Greater")]
        public void ReturnsCanonicalToken_WhenValueIsDefined(Comparison value, string expected)
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryFormat(value, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe(expected);
        }

        [Fact]
        public void ReturnsTransformedName_WhenNameTransformIsProvided()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions(), name => name.ToUpperInvariant());

            var success = engine.TryFormat(Comparison.NotEqual, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("NOTEQUAL");
        }

        [Fact]
        public void ReturnsEnumMemberValue_WhenNameTransformIsProvided()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions(), name => name.ToUpperInvariant());

            var success = engine.TryFormat(Comparison.Equal, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("equal_to");
        }

        [Fact]
        public void ReturnsFalse_WhenValueIsUndefinedAndEnumIsNotFlags()
        {
            var engine = new FlexibleEnumEngine<Comparison>(new FlexibleEnumOptions());

            var success = engine.TryFormat((Comparison)Random.Shared.Next(100, 1000), out var actual);

            success.ShouldBeFalse();
            actual.ShouldBeNull();
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsValueCombinesMembers()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryFormat(Permissions.Read | Permissions.Execute, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Read, exec");
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsUseCustomSeparator()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = "|" });

            var success = engine.TryFormat(Permissions.Read | Permissions.Write, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Read|Write");
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsUseUnsignedUnderlyingType()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions());

            var success = engine.TryFormat(BigFlags.Low | BigFlags.High, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Low, High");
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenSupportFlagsIsEnabledWithoutFlagsAttribute()
        {
            var engine = new FlexibleEnumEngine<Colors>(new FlexibleEnumOptions { SupportFlags = true });

            var success = engine.TryFormat(Colors.Red | Colors.Blue, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Red, Blue");
        }

        [Fact]
        public void ReturnsFalse_WhenFlagsValueHasUndefinedBitsAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryFormat(Permissions.Read | (Permissions)8, out var actual);

            success.ShouldBeFalse();
            actual.ShouldBeNull();
        }

        [Fact]
        public void IncludesUndefinedBitsAsNumber_WhenFlagsValueHasUndefinedBitsAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryFormat(Permissions.Read | (Permissions)8, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Read, 8");
        }

        [Fact]
        public void IncludesUndefinedBitsAsNumber_WhenUnsignedFlagsValueHasUndefinedBitsAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryFormat(BigFlags.Low | (BigFlags)2, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Low, 2");
        }

        [Fact]
        public void ReturnsFalse_WhenUnsignedFlagsValueHasUndefinedBitsAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<BigFlags>(new FlexibleEnumOptions());

            var success = engine.TryFormat(BigFlags.Low | (BigFlags)2, out var actual);

            success.ShouldBeFalse();
            actual.ShouldBeNull();
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsHaveNegativeMembers()
        {
            var engine = new FlexibleEnumEngine<NegativeFlags>(new FlexibleEnumOptions());

            var success = engine.TryFormat(NegativeFlags.Positive | NegativeFlags.Negative, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Negative, Positive");
        }

        [Fact]
        public void ReturnsFalse_WhenFlagsValueIsZeroWithoutZeroMemberAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<NoZeroFlags>(new FlexibleEnumOptions());

            var success = engine.TryFormat(default, out var actual);

            success.ShouldBeFalse();
            actual.ShouldBeNull();
        }

        [Fact]
        public void ReturnsFalse_WhenUnsignedFlagsValueIsZeroWithoutZeroMemberAndIntegersAreNotAllowed()
        {
            var engine = new FlexibleEnumEngine<NoZeroUnsignedFlags>(new FlexibleEnumOptions());

            var success = engine.TryFormat(default, out var actual);

            success.ShouldBeFalse();
            actual.ShouldBeNull();
        }

        [Fact]
        public void ReturnsZeroAsNumber_WhenFlagsValueIsZeroWithoutZeroMemberAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<NoZeroFlags>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryFormat(default, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("0");
        }

        [Fact]
        public void ReturnsZeroAsNumber_WhenUnsignedFlagsValueIsZeroWithoutZeroMemberAndIntegersAreAllowed()
        {
            var engine = new FlexibleEnumEngine<NoZeroUnsignedFlags>(new FlexibleEnumOptions { AllowIntegerValues = true });

            var success = engine.TryFormat(default, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("0");
        }

        [Fact]
        public void ReadsZeroNumberBack_WhenFlagsValueWithoutZeroMemberIsWrittenAsZero()
        {
            var engine = new FlexibleEnumEngine<NoZeroFlags>(new FlexibleEnumOptions { AllowIntegerValues = true });
            engine.TryFormat(default, out var token);

            var success = engine.TryParse(token, out var actual, out var error);

            success.ShouldBeTrue(error);
            actual.ShouldBe(default);
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsSeparatorHasSurroundingSpaces()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = " | " });

            var success = engine.TryFormat(Permissions.Read | Permissions.Execute, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Read | exec");
        }

        [Fact]
        public void ReturnsJoinedTokens_WhenFlagsSeparatorIsWhitespaceOnly()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions { FlagsSeparator = " " });

            var success = engine.TryFormat(Permissions.Read | Permissions.Execute, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("Read exec");
        }

        [Fact]
        public void ReturnsZeroMemberToken_WhenFlagsValueIsZeroAndZeroMemberExists()
        {
            var engine = new FlexibleEnumEngine<Permissions>(new FlexibleEnumOptions());

            var success = engine.TryFormat(Permissions.None, out var actual);

            success.ShouldBeTrue();
            actual.ShouldBe("None");
        }
    }
}
