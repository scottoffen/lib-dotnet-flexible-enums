using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using FlexibleEnums.Json;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Measures the first use of each converter in a new process: creating the converter and reading one value.
/// Each measurement runs in its own process, so the results include type initialization, reflection over the
/// enum, building the lookup tables, and JIT compilation. The Ten benchmarks create a converter for each of
/// ten enum types in the same process, to show whether the cost repeats for each enum type.
/// </summary>
[SimpleJob(RunStrategy.ColdStart, launchCount: 20, warmupCount: 0, iterationCount: 1, invocationCount: 1)]
public class ColdStartBenchmarks
{
    private static readonly JsonSerializerOptions Options = new();

    [Benchmark]
    public SmallEnum Small_BuiltIn() => Read<SmallEnum>(CreateBuiltIn<SmallEnum>(), "Pending");

    [Benchmark]
    public SmallEnum Small_Flexible() => Read<SmallEnum>(new FlexibleEnumConverter<SmallEnum>(), "Pending");

    [Benchmark]
    public MediumEnum Medium_BuiltIn() => Read<MediumEnum>(CreateBuiltIn<MediumEnum>(), "Value020");

    [Benchmark]
    public MediumEnum Medium_Flexible() => Read<MediumEnum>(new FlexibleEnumConverter<MediumEnum>(), "Value020");

    [Benchmark]
    public LargeEnum Large_BuiltIn() => Read<LargeEnum>(CreateBuiltIn<LargeEnum>(), "Value200");

    [Benchmark]
    public LargeEnum Large_Flexible() => Read<LargeEnum>(new FlexibleEnumConverter<LargeEnum>(), "Value200");

    [Benchmark]
    public int Ten_BuiltIn() =>
        ReadValue<ColdEnum01>(CreateBuiltIn<ColdEnum01>(), "Value20") +
        ReadValue<ColdEnum02>(CreateBuiltIn<ColdEnum02>(), "Value20") +
        ReadValue<ColdEnum03>(CreateBuiltIn<ColdEnum03>(), "Value20") +
        ReadValue<ColdEnum04>(CreateBuiltIn<ColdEnum04>(), "Value20") +
        ReadValue<ColdEnum05>(CreateBuiltIn<ColdEnum05>(), "Value20") +
        ReadValue<ColdEnum06>(CreateBuiltIn<ColdEnum06>(), "Value20") +
        ReadValue<ColdEnum07>(CreateBuiltIn<ColdEnum07>(), "Value20") +
        ReadValue<ColdEnum08>(CreateBuiltIn<ColdEnum08>(), "Value20") +
        ReadValue<ColdEnum09>(CreateBuiltIn<ColdEnum09>(), "Value20") +
        ReadValue<ColdEnum10>(CreateBuiltIn<ColdEnum10>(), "Value20");

    [Benchmark]
    public int Ten_Flexible() =>
        ReadValue<ColdEnum01>(new FlexibleEnumConverter<ColdEnum01>(), "Value20") +
        ReadValue<ColdEnum02>(new FlexibleEnumConverter<ColdEnum02>(), "Value20") +
        ReadValue<ColdEnum03>(new FlexibleEnumConverter<ColdEnum03>(), "Value20") +
        ReadValue<ColdEnum04>(new FlexibleEnumConverter<ColdEnum04>(), "Value20") +
        ReadValue<ColdEnum05>(new FlexibleEnumConverter<ColdEnum05>(), "Value20") +
        ReadValue<ColdEnum06>(new FlexibleEnumConverter<ColdEnum06>(), "Value20") +
        ReadValue<ColdEnum07>(new FlexibleEnumConverter<ColdEnum07>(), "Value20") +
        ReadValue<ColdEnum08>(new FlexibleEnumConverter<ColdEnum08>(), "Value20") +
        ReadValue<ColdEnum09>(new FlexibleEnumConverter<ColdEnum09>(), "Value20") +
        ReadValue<ColdEnum10>(new FlexibleEnumConverter<ColdEnum10>(), "Value20");

    private static JsonConverter<TEnum> CreateBuiltIn<TEnum>()
        where TEnum : struct, Enum =>
        (JsonConverter<TEnum>)new JsonStringEnumConverter<TEnum>().CreateConverter(typeof(TEnum), Options)!;

    private static int ReadValue<TEnum>(JsonConverter<TEnum> converter, string name)
        where TEnum : struct, Enum =>
        Convert.ToInt32(Read(converter, name));

    private static TEnum Read<TEnum>(JsonConverter<TEnum> converter, string name)
        where TEnum : struct, Enum
    {
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes($"\"{name}\""));
        reader.Read();

        return converter.Read(ref reader, typeof(TEnum), Options);
    }
}
