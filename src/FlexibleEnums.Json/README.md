# FlexibleEnums.Json

System.Text.Json converter for case-insensitive, alias-aware enum conversion.

FlexibleEnums.Json is a System.Text.Json converter for enums. It reads member names in any case, aliases declared with `[EnumAlias]`, and values declared with `[EnumMember]`, and it writes each value as a single canonical token. The `[EnumAlias]` attribute is in the `FlexibleEnums` package, which this package depends on.

## Example

The following example registers the factory, which creates a converter for every enum type, and converts values in both directions.

```csharp
using System.Runtime.Serialization;
using System.Text.Json;
using FlexibleEnums;
using FlexibleEnums.Json;

public enum Comparison
{
    [EnumAlias("eq")]
    [EnumMember(Value = "equal_to")]
    Equal,

    [EnumAlias("neq")]
    NotEqual
}

var options = new JsonSerializerOptions();
options.Converters.Add(new FlexibleEnumConverterFactory());

JsonSerializer.Deserialize<Comparison>("\"EQ\"", options);        // Comparison.Equal
JsonSerializer.Deserialize<Comparison>("\"equal_to\"", options);  // Comparison.Equal
JsonSerializer.Serialize(Comparison.Equal, options);               // "equal_to"
JsonSerializer.Serialize(Comparison.NotEqual, options);            // "NotEqual"
```

To apply the converter to a single enum, use `[JsonConverter(typeof(FlexibleEnumConverter<Comparison>))]`. Pass a `FlexibleEnumConverterOptions` to the factory or to the converter to allow integer values, apply a naming policy, or change how flags enums are handled.

## Limits

`FlexibleEnumConverterFactory` creates converters for enum types that are only known at run time, which requires reflection and runtime code generation. Trimming and native AOT do not support that, so an application that uses either must register `FlexibleEnumConverter<TEnum>` for each enum type, in the options that it passes to a source-generated `JsonSerializerContext`.

Full documentation is at https://scottoffen.github.io/lib-dotnet-flexible-enums.
