using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Compares the converters for a value that has three flags set. Both converters write the flags
/// separated by a comma and a space.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class FlagsBenchmarks
{
    private const PermissionsEnum Value = PermissionsEnum.Read | PermissionsEnum.Write | PermissionsEnum.Execute;

    private readonly ArrayBufferWriter<byte> _buffer = new();
    private readonly JsonSerializerOptions _options = new();
    private readonly byte[] _json = Encoding.UTF8.GetBytes("\"Read, Write, Execute\"");

    private Utf8JsonWriter _writer = null!;
    private JsonConverter<PermissionsEnum> _flexible = null!;
    private JsonConverter<PermissionsEnum> _builtIn = null!;

    [GlobalSetup]
    public void Setup()
    {
        _flexible = new FlexibleEnumConverter<PermissionsEnum>();
        _builtIn = ConverterHelpers.CreateBuiltIn<PermissionsEnum>(_options);
        _writer = new Utf8JsonWriter(_buffer);
    }

    [GlobalCleanup]
    public void Cleanup() => _writer.Dispose();

    [BenchmarkCategory("Read three flags"), Benchmark(Baseline = true)]
    public PermissionsEnum Read_Flags_BuiltIn() => ConverterHelpers.Read(_builtIn, _json, _options);

    [BenchmarkCategory("Read three flags"), Benchmark]
    public PermissionsEnum Read_Flags_Flexible() => ConverterHelpers.Read(_flexible, _json, _options);

    [BenchmarkCategory("Write three flags"), Benchmark(Baseline = true)]
    public long Write_Flags_BuiltIn() => ConverterHelpers.Write(_builtIn, Value, _writer, _buffer, _options);

    [BenchmarkCategory("Write three flags"), Benchmark]
    public long Write_Flags_Flexible() => ConverterHelpers.Write(_flexible, Value, _writer, _buffer, _options);
}
