---
sidebar_position: 7
---

# Integers

This page describes how numbers are handled when an enum is read and written, and the options that control it. The examples use the following enum.

```csharp
public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3
}
```

## Allowing Integers

A number is not accepted by default. The `AllowIntegerValues` option on the [Options](./options.md) page allows a number to be used in place of a name, either as a JSON number or as a string that contains only digits. The following table shows the result for each token.

| Token | `AllowIntegerValues` is `false` | `AllowIntegerValues` is `true` |
| ----- | ------------------------------- | ------------------------------ |
| `2` | Throws a `JsonException` | `Medium` |
| `"2"` | Throws a `JsonException` | `Medium` |

A string is a number when it consists of digits, with an optional minus sign at the start. A string such as `"+2"`, `" 2"`, or `"1.5"` is not a number, and it is resolved in the same way as any other string, which fails when it matches no name, `[EnumMember]` value, or [alias](./aliases.md).

A JSON number that is not an integer, such as `1.5`, or that does not fit the underlying type of the enum, is an error. A string of digits that does not fit the underlying type is not a number, so it fails in the same way as a string that matches nothing.

## Validating Integers

A number that is allowed must also be a value that the enum defines, unless the `RequireDefinedValuesForIntegers` option on the [Options](./options.md) page is `false`. The option is `true` by default. The following table shows the result for each token when `AllowIntegerValues` is `true`.

| Token | `RequireDefinedValuesForIntegers` is `true` | `RequireDefinedValuesForIntegers` is `false` |
| ----- | ------------------------------------------- | -------------------------------------------- |
| `2` | `Medium` | `Medium` |
| `5` | Throws a `JsonException` | `(Priority)5` |
| `"5"` | Throws a `JsonException` | `(Priority)5` |

For an enum that supports flags, a number is valid when all of its bits are defined, so it does not have to be one of the enum values. This is described on the [Flags](./flags.md) page.

## Writing Integers

A value is written as a string, whether or not integers are allowed. The only number that is written is the remainder of a flags value that has bits that no enum value defines, which is described on the [Flags](./flags.md#writing-flags-values) page.

A value that is not defined by an enum that does not support flags cannot be written. This is the case even when `RequireDefinedValuesForIntegers` is `false`, so `5` is read as `(Priority)5` but `(Priority)5` is not written.

## Numeric Enum Member Values

The `DisallowNumericEnumMemberValues` option on the [Options](./options.md) page controls whether an `[EnumMember]` value can be a string of digits. The option is `true` by default, so the converter for an enum that has such a value cannot be created. Creating it throws an `InvalidOperationException`.

When the option is `true`, a string token and a JSON number with the same digits resolve to the same enum value. When the option is `false`, a string token is compared to the names, `[EnumMember]` values, and aliases before it is treated as a number. The following enum has an `[EnumMember]` value that is a string of digits.

```csharp
using System.Runtime.Serialization;

public enum Level
{
    Basic = 1,

    [EnumMember(Value = "2")]
    Advanced = 7,

    Expert = 2
}
```

When `DisallowNumericEnumMemberValues` is `false` and `AllowIntegerValues` is `true`, the string `"2"` resolves to `Advanced`, because it matches the `[EnumMember]` value. The JSON number `2` resolves to `Expert`, because it is the value of `Expert`.

:::warning
Because the same digits resolve to different enum values depending on whether the token is a string or a JSON number, set `DisallowNumericEnumMemberValues` to `false` only when you have a business reason to, such as an existing contract that requires `[EnumMember]` values that are strings of digits.
:::

## Errors

A failed read or write throws a `JsonException`, except where the table says otherwise. The following table shows the messages that are specific to integers, where `{enum}` is the name of the enum type without its namespace. The other messages are listed on the [Reading and Writing](./reading-and-writing.md#errors) page.

| Failure | Message |
| ------- | ------- |
| A JSON number is not an integer, or does not fit the underlying type | `Invalid numeric value for {enum}.` |
| A number is not defined by an enum that does not support flags | `Value '{value}' is not defined for {enum}.` |
| A number has bits that no enum value defines, for an enum that supports flags | `Value '{value}' contains undefined bits for flags enum {enum}.` |
| An `[EnumMember]` value is a string of digits, and numeric values are disallowed | `Numeric EnumMember.Value '{value}' is not allowed for {enum}.{member}. Set DisallowNumericEnumMemberValues to false to permit this.` (an `InvalidOperationException`) |
