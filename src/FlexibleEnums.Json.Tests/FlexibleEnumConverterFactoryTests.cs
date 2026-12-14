using System.Text.Json;

namespace FlexibleEnums.Json.Tests;

public class FlexibleEnumConverterFactoryTests
{
    public class Constructor : FlexibleEnumConverterFactoryTests
    {
        [Fact]
        public void Throws_WhenOptionsIsNull()
        {
            var exception = Should.Throw<ArgumentNullException>(() => new FlexibleEnumConverterFactory(null!));

            exception.ParamName.ShouldBe("options");
        }
    }

    public class CanConvert : FlexibleEnumConverterFactoryTests
    {
        [Theory]
        [InlineData(typeof(Comparison), true)]
        [InlineData(typeof(Permissions), true)]
        [InlineData(typeof(int), false)]
        [InlineData(typeof(string), false)]
        public void ReturnsExpectedResult_BasedOnWhetherTypeIsEnum(Type type, bool expected)
        {
            var factory = new FlexibleEnumConverterFactory();

            var actual = factory.CanConvert(type);

            actual.ShouldBe(expected);
        }
    }

    public class CreateConverter : FlexibleEnumConverterFactoryTests
    {
        [Fact]
        public void ReturnsConverterForEnumType_WhenUsingDefaultOptions()
        {
            var factory = new FlexibleEnumConverterFactory();

            var actual = factory.CreateConverter(typeof(Comparison), new JsonSerializerOptions());

            actual.ShouldBeOfType<FlexibleEnumConverter<Comparison>>();
        }

        [Fact]
        public void CreatesConverterWithDefaultOptions_WhenFactoryHasNoOptions()
        {
            var serializerOptions = new JsonSerializerOptions();
            serializerOptions.Converters.Add(new FlexibleEnumConverterFactory());

            Should.Throw<JsonException>(() => JsonSerializer.Deserialize<Comparison>("1", serializerOptions));
        }

        [Fact]
        public void CreatesConverterWithFactoryOptions_WhenFactoryHasOptions()
        {
            var serializerOptions = new JsonSerializerOptions();
            serializerOptions.Converters.Add(
                new FlexibleEnumConverterFactory(new FlexibleEnumConverterOptions { AllowIntegerValues = true }));

            var actual = JsonSerializer.Deserialize<Comparison>("2", serializerOptions);

            actual.ShouldBe(Comparison.NotEqual);
        }

        [Fact]
        public void ThrowsInvalidOperationException_WhenEnumHasConflictingAliases()
        {
            var factory = new FlexibleEnumConverterFactory();

            var exception = Should.Throw<InvalidOperationException>(
                () => factory.CreateConverter(typeof(DuplicateAlias), new JsonSerializerOptions()));

            exception.Message.ShouldBe(string.Format(
                FlexibleEnumEngine<DuplicateAlias>.DuplicateToken, "alias", "dup", nameof(DuplicateAlias)));
        }
    }
}
