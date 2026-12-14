---
sidebar_position: 1
---

# Getting Started

FlexibleEnums reads .NET enums from names in any case, from [aliases](./aliases.md) declared with `[EnumAlias]`, and from values declared with `[EnumMember]`. It writes each value as a single [canonical token](./reading-and-writing.md#writing-values), which is the `[EnumMember]` value when there is one and the name otherwise. This page describes the packages and shows a complete example.

## Packages

Serializer support is provided by separate packages, and System.Text.Json is supported today. The following table describes what each package contains.

| Package | Contents |
| ------- | -------- |
| `FlexibleEnums` | The `[EnumAlias]` attribute and the options that are shared by all serializers. It has no serializer dependency, so a project that defines enums can reference it without referencing a serializer. |
| `FlexibleEnums.Json` | The System.Text.Json converter and converter factory. It depends on `FlexibleEnums`. |

## Example

The following example defines an enum with aliases and a canonical value, registers the factory, and converts values in both directions.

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

`"EQ"` resolves to `Equal` because aliases are matched without regard to case, and `"equal_to"` resolves to `Equal` because that is its `[EnumMember]` value. `Equal` is written as `"equal_to"`, and `NotEqual` is written as its name because it has no `[EnumMember]` value.

:::note
To register the converter in an ASP.NET Core application, see [Registering in ASP.NET Core](./json-converter.md#registering-in-aspnet-core).
:::

## Next Steps

The following pages describe the rest of the library.

- [Json Converter](./json-converter.md) describes how to register the converter, including in ASP.NET Core.
- [Trimming and AOT](./aot-and-trimming.md) describes how to use the converter in an application that is trimmed or compiled with native AOT.
- [Reading and Writing](./reading-and-writing.md) describes the tokens that are read and written, and the errors.
- [Aliases](./aliases.md) describes how to declare aliases.
- [Flags](./flags.md) describes how enums that combine values are read and written.
- [Integers](./integers.md) describes how numbers are read and validated.
- [Options](./options.md) lists every option and its default.
