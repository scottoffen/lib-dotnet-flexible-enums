---
sidebar_position: 8
---

# Options

This page is a reference for the options that control how enums are read and written. The options that do not depend on a serializer are in the `FlexibleEnumOptions` class in the `FlexibleEnums` package. A serializer package derives a class from it that adds the options that are specific to that serializer. For System.Text.Json, that is the `FlexibleEnumConverterOptions` class in the `FlexibleEnums.Json` package, which adds `NamingPolicy`.

## Setting Options

Pass a `FlexibleEnumConverterOptions` to the constructor of `FlexibleEnumConverterFactory`. The factory applies the same options to the converter for every enum type. The constructor of `FlexibleEnumConverter<TEnum>` takes the same argument, to set options for a single enum type, as described in [Options for One Enum](./json-converter.md#options-for-one-enum). Registration is described on the [Json Converter](./json-converter.md) page.

```csharp
using System.Text.Json;
using FlexibleEnums.Json;

var options = new JsonSerializerOptions();

options.Converters.Add(new FlexibleEnumConverterFactory(new FlexibleEnumConverterOptions
{
    AllowIntegerValues = true,
    NamingPolicy = JsonNamingPolicy.CamelCase
}));
```

## Shared Options

The following table lists the options in `FlexibleEnumOptions`, which every serializer package supports. Each description ends with a link to the page that explains how the option changes the result.

| Option | Type | Default | Description |
| ------ | ---- | ------- | ----------- |
| `AllowIntegerValues` | `bool` | `false` | Allows a JSON number, or a string of digits, to be read as an enum value. See [Allowing Integers](./integers.md#allowing-integers). |
| `RequireDefinedValuesForIntegers` | `bool` | `true` | Requires a number that is read to be a value that the enum defines. For an enum that supports flags, it requires that no undefined bits are set. It applies only when `AllowIntegerValues` is `true`. See [Validating Integers](./integers.md#validating-integers). |
| `DisallowNumericEnumMemberValues` | `bool` | `true` | Throws an `InvalidOperationException` when the converter is created for an enum that has an `[EnumMember]` value that is a string of digits. See [Numeric Enum Member Values](./integers.md#numeric-enum-member-values). |
| `SupportFlags` | `bool` | `false` | Reads and writes an enum that does not have the `[Flags]` attribute as a flags enum. An enum that has the attribute supports flags whatever the value of this option. See [Flags](./flags.md). |
| `FlagsSeparator` | `string` | `", "` | Sets the text that is written between the values of a flags enum. A value is read by splitting it at the text without its leading and trailing whitespace. Setting it to `null` or an empty string sets it to the default. See [Flags](./flags.md). |

## System.Text.Json Options

The following table lists the options that `FlexibleEnumConverterOptions` adds to the shared options. They apply only to the System.Text.Json converter.

| Option | Type | Default | Description |
| ------ | ---- | ------- | ----------- |
| `NamingPolicy` | `JsonNamingPolicy?` | `null` | Sets a naming policy that is applied to the name of an enum value that has no `[EnumMember]` value, to create the token that is written, which also resolves to the enum value. See [Writing Values](./reading-and-writing.md#writing-values). |
