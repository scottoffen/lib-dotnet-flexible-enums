using System.Buffers;
using System.Text;
using System.Text.Json;

namespace FlexibleEnums.Json.Tests;

public class FlexibleEnumConverterTests
{
    protected sealed class BufferSegment : ReadOnlySequenceSegment<byte>
    {
        public BufferSegment(ReadOnlyMemory<byte> memory)
        {
            Memory = memory;
        }

        public BufferSegment Append(ReadOnlyMemory<byte> memory)
        {
            var next = new BufferSegment(memory) { RunningIndex = RunningIndex + Memory.Length };
            Next = next;

            return next;
        }
    }

    protected static FlexibleEnumConverterOptions CreateIntegerOptions()
    {
        return new FlexibleEnumConverterOptions { AllowIntegerValues = true };
    }

    protected static TEnum Deserialize<TEnum>(string json, FlexibleEnumConverterOptions? options = null)
        where TEnum : struct, Enum
    {
        var serializerOptions = new JsonSerializerOptions();
        serializerOptions.Converters.Add(new FlexibleEnumConverter<TEnum>(options ?? new FlexibleEnumConverterOptions()));

        return JsonSerializer.Deserialize<TEnum>(json, serializerOptions);
    }

    protected static string Serialize<TEnum>(TEnum value, FlexibleEnumConverterOptions? options = null)
        where TEnum : struct, Enum
    {
        var serializerOptions = new JsonSerializerOptions();
        serializerOptions.Converters.Add(new FlexibleEnumConverter<TEnum>(options ?? new FlexibleEnumConverterOptions()));

        return JsonSerializer.Serialize(value, serializerOptions);
    }

    public class Constructor : FlexibleEnumConverterTests
    {
        [Fact]
        public void Throws_WhenOptionsIsNull()
        {
            var exception = Should.Throw<ArgumentNullException>(() => new FlexibleEnumConverter<Comparison>(null!));

            exception.ParamName.ShouldBe("options");
        }

        [Fact]
        public void Throws_WhenEnumHasConflictingAliases()
        {
            var exception = Should.Throw<InvalidOperationException>(() => new FlexibleEnumConverter<DuplicateAlias>());

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<DuplicateAlias>.DuplicateToken, "alias", "dup", nameof(DuplicateAlias)));
        }

        [Fact]
        public void DoesNotThrow_WhenUsingDefaultOptions()
        {
            Should.NotThrow(() => new FlexibleEnumConverter<Comparison>());
        }
    }

    public class Read : FlexibleEnumConverterTests
    {
        [Theory]
        [InlineData("\"Equal\"")]
        [InlineData("\"EQUAL\"")]
        [InlineData("\"eq\"")]
        [InlineData("\"equal_to\"")]
        public void ReturnsValue_WhenStringIsNameAliasOrCanonicalValue(string json)
        {
            var actual = Deserialize<Comparison>(json);

            actual.ShouldBe(Comparison.Equal);
        }

        [Fact]
        public void ReturnsValue_WhenStringContainsEscapeSequences()
        {
            var actual = Deserialize<Comparison>("\"\\u0045qual\"");

            actual.ShouldBe(Comparison.Equal);
        }

        [Fact]
        public void ReturnsValue_WhenTokenIsSplitAcrossBufferSegments()
        {
            var first = new BufferSegment(Encoding.UTF8.GetBytes("\"equal"));
            var last = first.Append(Encoding.UTF8.GetBytes("_to\""));
            var sequence = new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);
            var reader = new Utf8JsonReader(sequence);
            reader.Read();

            var actual = new FlexibleEnumConverter<Comparison>().Read(ref reader, typeof(Comparison), new JsonSerializerOptions());

            actual.ShouldBe(Comparison.Equal);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        public void Throws_WhenUnknownStringIsAroundTheStackBufferSize(int offset)
        {
            var length = FlexibleEnumConverter<Comparison>.StackBufferLength - 1 + offset;
            var token = new string(Guid.NewGuid().ToString("N")[0], length);

            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>($"\"{token}\""));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Fact]
        public void Throws_WhenUnknownStringIsLongerThanTheStackBuffer()
        {
            var token = string.Concat(Enumerable.Repeat(Guid.NewGuid().ToString(), 10));

            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>($"\"{token}\""));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsCombinedValue_WhenStringContainsFlags()
        {
            var actual = Deserialize<Permissions>("\"Read, write\"");

            actual.ShouldBe(Permissions.Read | Permissions.Write);
        }

        [Fact]
        public void Throws_WhenStringIsUnknown()
        {
            var token = Guid.NewGuid().ToString();

            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>($"\"{token}\""));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumEngine<Comparison>.UnableToConvert, token, nameof(Comparison)));
        }

        [Fact]
        public void Throws_WhenStringIsEmpty()
        {
            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>("\"\""));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumEngine<Comparison>.NullOrEmptyToken, nameof(Comparison)));
        }

        [Theory]
        [InlineData("true", JsonTokenType.True)]
        [InlineData("false", JsonTokenType.False)]
        public void Throws_WhenTokenIsNeitherStringNorNumber(string json, JsonTokenType tokenType)
        {
            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>(json));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumConverter<Comparison>.ExpectedString, nameof(Comparison), tokenType));
        }

        [Fact]
        public void Throws_WhenTokenIsNeitherStringNorNumberAndIntegersAreAllowed()
        {
            var exception = Should.Throw<JsonException>(
                () => Deserialize<Comparison>("true", CreateIntegerOptions()));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumConverter<Comparison>.ExpectedStringOrNumber, nameof(Comparison), JsonTokenType.True));
        }

        [Fact]
        public void Throws_WhenNumberIsUsedAndIntegersAreNotAllowed()
        {
            var exception = Should.Throw<JsonException>(() => Deserialize<Comparison>("1"));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumConverter<Comparison>.NumbersNotAllowed, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsValue_WhenNumberIsUsedAndIntegersAreAllowed()
        {
            var actual = Deserialize<Comparison>("2", CreateIntegerOptions());

            actual.ShouldBe(Comparison.NotEqual);
        }

        [Fact]
        public void Throws_WhenNumberIsUndefinedAndDefinedValuesAreRequired()
        {
            var number = Random.Shared.Next(100, 1000);

            var exception = Should.Throw<JsonException>(
                () => Deserialize<Comparison>(number.ToString(), CreateIntegerOptions()));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumEngine<Comparison>.ValueNotDefined, number, nameof(Comparison)));
        }

        [Fact]
        public void ReturnsUndefinedValue_WhenNumberIsUndefinedAndDefinedValuesAreNotRequired()
        {
            var number = Random.Shared.Next(100, 1000);
            var options = new FlexibleEnumConverterOptions { AllowIntegerValues = true, RequireDefinedValuesForIntegers = false };

            var actual = Deserialize<Comparison>(number.ToString(), options);

            ((int)actual).ShouldBe(number);
        }

        [Theory]
        [InlineData("1.5")]
        [InlineData("300")]
        public void Throws_WhenNumberDoesNotFitUnderlyingType(string json)
        {
            var exception = Should.Throw<JsonException>(() => Deserialize<ByteEnum>(json, CreateIntegerOptions()));

            exception.Message.ShouldStartWith(string.Format(
                FlexibleEnumConverter<ByteEnum>.InvalidNumericValue, nameof(ByteEnum)));
            exception.InnerException.ShouldBeOfType<FormatException>();
        }

        [Fact]
        public void ReturnsValue_ForSByteUnderlyingType()
        {
            Deserialize<SByteEnum>("1", CreateIntegerOptions()).ShouldBe(SByteEnum.One);
        }

        [Fact]
        public void ReturnsNegativeValue_ForSByteUnderlyingType()
        {
            Deserialize<SByteEnum>("-1", CreateIntegerOptions()).ShouldBe(SByteEnum.MinusOne);
        }

        [Fact]
        public void ReturnsValue_ForByteUnderlyingType()
        {
            Deserialize<ByteEnum>("1", CreateIntegerOptions()).ShouldBe(ByteEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForShortUnderlyingType()
        {
            Deserialize<ShortEnum>("1", CreateIntegerOptions()).ShouldBe(ShortEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForUShortUnderlyingType()
        {
            Deserialize<UShortEnum>("1", CreateIntegerOptions()).ShouldBe(UShortEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForIntUnderlyingType()
        {
            Deserialize<IntEnum>("1", CreateIntegerOptions()).ShouldBe(IntEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForUIntUnderlyingType()
        {
            Deserialize<UIntEnum>("1", CreateIntegerOptions()).ShouldBe(UIntEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForLongUnderlyingType()
        {
            Deserialize<LongEnum>("1", CreateIntegerOptions()).ShouldBe(LongEnum.One);
        }

        [Fact]
        public void ReturnsValue_ForULongUnderlyingType()
        {
            Deserialize<ULongEnum>("1", CreateIntegerOptions()).ShouldBe(ULongEnum.One);
        }
    }

    public class Write : FlexibleEnumConverterTests
    {
        [Theory]
        [InlineData(Comparison.Equal, "\"equal_to\"")]
        [InlineData(Comparison.NotEqual, "\"NotEqual\"")]
        public void WritesCanonicalToken_WhenValueIsDefined(Comparison value, string expected)
        {
            var actual = Serialize(value);

            actual.ShouldBe(expected);
        }

        [Fact]
        public void AppliesNamingPolicy_WhenMemberHasNoEnumMemberValue()
        {
            var options = new FlexibleEnumConverterOptions { NamingPolicy = JsonNamingPolicy.CamelCase };

            var actual = Serialize(Comparison.NotEqual, options);

            actual.ShouldBe("\"notEqual\"");
        }

        [Fact]
        public void PrefersEnumMemberValue_OverNamingPolicy()
        {
            var options = new FlexibleEnumConverterOptions { NamingPolicy = JsonNamingPolicy.CamelCase };

            var actual = Serialize(Comparison.Equal, options);

            actual.ShouldBe("\"equal_to\"");
        }

        [Fact]
        public void WritesJoinedTokens_WhenValueIsCombinedFlags()
        {
            var actual = Serialize(Permissions.Read | Permissions.Write);

            actual.ShouldBe("\"Read, Write\"");
        }

        [Fact]
        public void Throws_WhenValueHasNoCanonicalRepresentation()
        {
            var number = Random.Shared.Next(100, 1000);

            var exception = Should.Throw<JsonException>(() => Serialize((Comparison)number));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumConverter<Comparison>.CannotSerialize, number, nameof(Comparison)));
        }
    }
}
