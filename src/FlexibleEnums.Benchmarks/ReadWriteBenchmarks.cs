using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Compares <see cref="FlexibleEnumConverter{TEnum}"/> with <see cref="JsonStringEnumConverter{TEnum}"/>
/// by calling each converter's Read and Write methods directly, so the results do not include
/// JsonSerializer overhead.
/// </summary>
[MemoryDiagnoser]
[GenericTypeArguments(typeof(SmallEnum))]
[GenericTypeArguments(typeof(MediumEnum))]
[GenericTypeArguments(typeof(LargeEnum))]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ReadWriteBenchmarks<TEnum>
    where TEnum : struct, Enum
{
    private readonly ArrayBufferWriter<byte> _buffer = new();
    private readonly JsonSerializerOptions _options = new();

    private Utf8JsonWriter _writer = null!;
    private JsonConverter<TEnum> _flexible = null!;
    private JsonConverter<TEnum> _flexibleSnakeCase = null!;
    private JsonConverter<TEnum> _builtIn = null!;
    private JsonConverter<TEnum> _builtInSnakeCase = null!;
    private byte[] _exactName = null!;
    private byte[] _differentCase = null!;
    private TEnum _value;

    [GlobalSetup]
    public void Setup()
    {
        // The last value is read and written, so a lookup that scans the values pays its full cost.
        var name = Enum.GetNames<TEnum>()[^1];
        _value = Enum.Parse<TEnum>(name);

        _exactName = Encoding.UTF8.GetBytes($"\"{name}\"");
        _differentCase = Encoding.UTF8.GetBytes($"\"{name.ToUpperInvariant()}\"");

        _flexible = new FlexibleEnumConverter<TEnum>();
        _builtIn = CreateBuiltIn(new JsonStringEnumConverter<TEnum>());

        _flexibleSnakeCase = new FlexibleEnumConverter<TEnum>(
            new FlexibleEnumConverterOptions { NamingPolicy = JsonNamingPolicy.SnakeCaseLower });
        _builtInSnakeCase = CreateBuiltIn(new JsonStringEnumConverter<TEnum>(JsonNamingPolicy.SnakeCaseLower));

        _writer = new Utf8JsonWriter(_buffer);
    }

    [GlobalCleanup]
    public void Cleanup() => _writer.Dispose();

    [BenchmarkCategory("Read exact name"), Benchmark(Baseline = true)]
    public TEnum Read_ExactName_BuiltIn() => Read(_builtIn, _exactName);

    [BenchmarkCategory("Read exact name"), Benchmark]
    public TEnum Read_ExactName_Flexible() => Read(_flexible, _exactName);

    [BenchmarkCategory("Read different case"), Benchmark(Baseline = true)]
    public TEnum Read_DifferentCase_BuiltIn() => Read(_builtIn, _differentCase);

    [BenchmarkCategory("Read different case"), Benchmark]
    public TEnum Read_DifferentCase_Flexible() => Read(_flexible, _differentCase);

    [BenchmarkCategory("Write name"), Benchmark(Baseline = true)]
    public long Write_Name_BuiltIn() => Write(_builtIn);

    [BenchmarkCategory("Write name"), Benchmark]
    public long Write_Name_Flexible() => Write(_flexible);

    [BenchmarkCategory("Write with naming policy"), Benchmark(Baseline = true)]
    public long Write_NamingPolicy_BuiltIn() => Write(_builtInSnakeCase);

    [BenchmarkCategory("Write with naming policy"), Benchmark]
    public long Write_NamingPolicy_Flexible() => Write(_flexibleSnakeCase);

    // JsonStringEnumConverter<T> is a converter factory. The converter that it creates does the reading and writing.
    private JsonConverter<TEnum> CreateBuiltIn(JsonStringEnumConverter<TEnum> factory) =>
        (JsonConverter<TEnum>)factory.CreateConverter(typeof(TEnum), _options)!;

    private TEnum Read(JsonConverter<TEnum> converter, byte[] json)
    {
        var reader = new Utf8JsonReader(json);
        reader.Read();

        return converter.Read(ref reader, typeof(TEnum), _options);
    }

    private long Write(JsonConverter<TEnum> converter)
    {
        _buffer.ResetWrittenCount();
        _writer.Reset(_buffer);

        converter.Write(_writer, _value, _options);
        _writer.Flush();

        return _writer.BytesCommitted;
    }
}
