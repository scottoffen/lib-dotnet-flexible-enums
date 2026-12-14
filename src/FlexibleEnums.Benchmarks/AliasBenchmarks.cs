using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Measures reading an alias, which the built-in converter does not support, against reading the name
/// with the same converter. Also compares the canonical value, which both converters support through
/// <see cref="System.Runtime.Serialization.EnumMemberAttribute"/> and
/// <see cref="JsonStringEnumMemberNameAttribute"/>.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class AliasBenchmarks
{
    private const ComparisonEnum Value = ComparisonEnum.LessThan;

    private readonly ArrayBufferWriter<byte> _buffer = new();
    private readonly JsonSerializerOptions _options = new();
    private readonly byte[] _name = Encoding.UTF8.GetBytes("\"LessThan\"");
    private readonly byte[] _alias = Encoding.UTF8.GetBytes("\"lt\"");
    private readonly byte[] _canonical = Encoding.UTF8.GetBytes("\"less_than\"");

    private Utf8JsonWriter _writer = null!;
    private JsonConverter<ComparisonEnum> _flexible = null!;
    private JsonConverter<ComparisonEnum> _builtIn = null!;

    [GlobalSetup]
    public void Setup()
    {
        _flexible = new FlexibleEnumConverter<ComparisonEnum>();
        _builtIn = ConverterHelpers.CreateBuiltIn<ComparisonEnum>(_options);
        _writer = new Utf8JsonWriter(_buffer);
    }

    [GlobalCleanup]
    public void Cleanup() => _writer.Dispose();

    [BenchmarkCategory("Read alias"), Benchmark(Baseline = true)]
    public ComparisonEnum Read_Name_Flexible() => ConverterHelpers.Read(_flexible, _name, _options);

    [BenchmarkCategory("Read alias"), Benchmark]
    public ComparisonEnum Read_Alias_Flexible() => ConverterHelpers.Read(_flexible, _alias, _options);

    [BenchmarkCategory("Read canonical value"), Benchmark(Baseline = true)]
    public ComparisonEnum Read_Canonical_BuiltIn() => ConverterHelpers.Read(_builtIn, _canonical, _options);

    [BenchmarkCategory("Read canonical value"), Benchmark]
    public ComparisonEnum Read_Canonical_Flexible() => ConverterHelpers.Read(_flexible, _canonical, _options);

    [BenchmarkCategory("Write canonical value"), Benchmark(Baseline = true)]
    public long Write_Canonical_BuiltIn() => ConverterHelpers.Write(_builtIn, Value, _writer, _buffer, _options);

    [BenchmarkCategory("Write canonical value"), Benchmark]
    public long Write_Canonical_Flexible() => ConverterHelpers.Write(_flexible, Value, _writer, _buffer, _options);
}
