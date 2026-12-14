using System.Buffers;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Compares <see cref="JsonSerializer"/> with <see cref="FlexibleEnumConverterFactory"/> against
/// <see cref="JsonStringEnumConverter"/> for an object with four enum properties, and for an array of 100 of them.
/// The JSON that is read is written by the built-in converter, and uses only tokens that both converters read.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ObjectBenchmarks
{
    private const int ArrayLength = 100;

    private readonly ArrayBufferWriter<byte> _buffer = new();

    private JsonSerializerOptions _builtIn = null!;
    private JsonSerializerOptions _flexible = null!;
    private Utf8JsonWriter _writer = null!;
    private Order _order = null!;
    private Order[] _orders = null!;
    private byte[] _orderJson = null!;
    private byte[] _ordersJson = null!;

    [GlobalSetup]
    public void Setup()
    {
        _builtIn = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        _flexible = new JsonSerializerOptions { Converters = { new FlexibleEnumConverterFactory() } };
        _writer = new Utf8JsonWriter(_buffer);

        _orders = new Order[ArrayLength];

        for (var i = 0; i < ArrayLength; i++)
        {
            _orders[i] = new Order
            {
                Id = i,
                Customer = $"Customer {i}",
                Comparison = (ComparisonEnum)(i % 4 + 1),
                Permissions = (PermissionsEnum)(i % 7 + 1),
                Priority = (PriorityEnum)(i % 3 + 1),
                Status = (SmallEnum)(i % 3)
            };
        }

        _order = _orders[0];
        _orderJson = JsonSerializer.SerializeToUtf8Bytes(_order, _builtIn);
        _ordersJson = JsonSerializer.SerializeToUtf8Bytes(_orders, _builtIn);
    }

    [GlobalCleanup]
    public void Cleanup() => _writer.Dispose();

    [BenchmarkCategory("Deserialize object"), Benchmark(Baseline = true)]
    public Order? Deserialize_Object_BuiltIn() => JsonSerializer.Deserialize<Order>(_orderJson, _builtIn);

    [BenchmarkCategory("Deserialize object"), Benchmark]
    public Order? Deserialize_Object_Flexible() => JsonSerializer.Deserialize<Order>(_orderJson, _flexible);

    [BenchmarkCategory("Serialize object"), Benchmark(Baseline = true)]
    public long Serialize_Object_BuiltIn() => Serialize(_order, _builtIn);

    [BenchmarkCategory("Serialize object"), Benchmark]
    public long Serialize_Object_Flexible() => Serialize(_order, _flexible);

    [BenchmarkCategory("Deserialize 100 objects"), Benchmark(Baseline = true)]
    public Order[]? Deserialize_Array_BuiltIn() => JsonSerializer.Deserialize<Order[]>(_ordersJson, _builtIn);

    [BenchmarkCategory("Deserialize 100 objects"), Benchmark]
    public Order[]? Deserialize_Array_Flexible() => JsonSerializer.Deserialize<Order[]>(_ordersJson, _flexible);

    [BenchmarkCategory("Serialize 100 objects"), Benchmark(Baseline = true)]
    public long Serialize_Array_BuiltIn() => Serialize(_orders, _builtIn);

    [BenchmarkCategory("Serialize 100 objects"), Benchmark]
    public long Serialize_Array_Flexible() => Serialize(_orders, _flexible);

    private long Serialize<T>(T value, JsonSerializerOptions options)
    {
        _buffer.ResetWrittenCount();
        _writer.Reset(_buffer);

        JsonSerializer.Serialize(_writer, value, options);
        _writer.Flush();

        return _writer.BytesCommitted;
    }
}

public sealed class Order
{
    public int Id { get; set; }

    public string Customer { get; set; } = string.Empty;

    public ComparisonEnum Comparison { get; set; }

    public PermissionsEnum Permissions { get; set; }

    public PriorityEnum Priority { get; set; }

    public SmallEnum Status { get; set; }
}
