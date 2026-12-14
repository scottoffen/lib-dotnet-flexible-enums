using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Compares the converters when reading an integer, as a JSON number and as a string of digits.
/// <see cref="FlexibleEnumOptions.AllowIntegerValues"/> is enabled for <see cref="FlexibleEnumConverter{TEnum}"/>,
/// and the built-in converter allows integers by default.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class IntegerBenchmarks
{
    private readonly JsonSerializerOptions _options = new();
    private readonly byte[] _number = Encoding.UTF8.GetBytes("2");
    private readonly byte[] _numericString = Encoding.UTF8.GetBytes("\"2\"");

    private JsonConverter<PriorityEnum> _flexible = null!;
    private JsonConverter<PriorityEnum> _builtIn = null!;

    [GlobalSetup]
    public void Setup()
    {
        _flexible = new FlexibleEnumConverter<PriorityEnum>(new FlexibleEnumConverterOptions { AllowIntegerValues = true });
        _builtIn = ConverterHelpers.CreateBuiltIn<PriorityEnum>(_options);
    }

    [BenchmarkCategory("Read number"), Benchmark(Baseline = true)]
    public PriorityEnum Read_Number_BuiltIn() => ConverterHelpers.Read(_builtIn, _number, _options);

    [BenchmarkCategory("Read number"), Benchmark]
    public PriorityEnum Read_Number_Flexible() => ConverterHelpers.Read(_flexible, _number, _options);

    [BenchmarkCategory("Read numeric string"), Benchmark(Baseline = true)]
    public PriorityEnum Read_NumericString_BuiltIn() => ConverterHelpers.Read(_builtIn, _numericString, _options);

    [BenchmarkCategory("Read numeric string"), Benchmark]
    public PriorityEnum Read_NumericString_Flexible() => ConverterHelpers.Read(_flexible, _numericString, _options);
}
