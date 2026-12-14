using System.Buffers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlexibleEnums.Benchmarks;

/// <summary>
/// Calls a converter's Read and Write methods directly, so the results do not include JsonSerializer overhead.
/// </summary>
internal static class ConverterHelpers
{
    /// <summary>
    /// Creates the converter that <see cref="JsonStringEnumConverter{TEnum}"/> creates. The type is a converter
    /// factory, so the creation is not done by the type itself.
    /// </summary>
    public static JsonConverter<TEnum> CreateBuiltIn<TEnum>(JsonSerializerOptions options)
        where TEnum : struct, Enum
    {
        return (JsonConverter<TEnum>)new JsonStringEnumConverter<TEnum>().CreateConverter(typeof(TEnum), options)!;
    }

    public static TEnum Read<TEnum>(JsonConverter<TEnum> converter, byte[] json, JsonSerializerOptions options)
        where TEnum : struct, Enum
    {
        var reader = new Utf8JsonReader(json);
        reader.Read();

        return converter.Read(ref reader, typeof(TEnum), options);
    }

    public static long Write<TEnum>(
        JsonConverter<TEnum> converter,
        TEnum value,
        Utf8JsonWriter writer,
        ArrayBufferWriter<byte> buffer,
        JsonSerializerOptions options)
        where TEnum : struct, Enum
    {
        buffer.ResetWrittenCount();
        writer.Reset(buffer);

        converter.Write(writer, value, options);
        writer.Flush();

        return writer.BytesCommitted;
    }
}
