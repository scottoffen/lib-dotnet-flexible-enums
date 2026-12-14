---
sidebar_position: 4
---

# Reading and Writing

This page describes which tokens resolve to an enum value, which token is written for an enum value, and the errors that are reported when a conversion fails. The examples use the following enum.

```csharp
using System.Runtime.Serialization;
using FlexibleEnums;

public enum Comparison
{
    [EnumAlias("eq")]
    [EnumMember(Value = "equal_to")]
    Equal,

    [EnumAlias("neq")]
    NotEqual
}
```

## Reading Values

A string token is compared to the name, the `[EnumMember]` value, and the [aliases](./aliases.md) of each enum value. The comparison ignores case, and a token that matches one of them resolves to that enum value. The following table shows the tokens that resolve to each value of `Comparison`.

| Token | Resolves to | Matched against |
| ----- | ------- | --------------- |
| `"Equal"`, `"equal"`, `"EQUAL"` | `Equal` | The name |
| `"equal_to"`, `"EQUAL_TO"` | `Equal` | The `[EnumMember]` value |
| `"eq"`, `"EQ"` | `Equal` | The `[EnumAlias]` value |
| `"NotEqual"`, `"notequal"` | `NotEqual` | The name |
| `"neq"`, `"NEQ"` | `NotEqual` | The `[EnumAlias]` value |

An enum value can be resolved from its name even when it has an `[EnumMember]` value. For example, `"Equal"` resolves to `Equal`, although `Equal` is written as `"equal_to"`.

A naming policy, which is set with the `NamingPolicy` option on the [Options](./options.md#systemtextjson-options) page, changes the token that is written for an enum value that has no `[EnumMember]` attribute, and the enum value can be resolved from that token and from its name. For example, with `JsonNamingPolicy.SnakeCaseLower`, an enum value named `InProgress` is written as `"in_progress"`, and both `"in_progress"` and `"InProgress"` resolve to `InProgress`, without an attribute on the enum value.

A token is not trimmed before it is matched, so `" eq"` does not resolve to `Equal`. Spaces around the parts of a flags value are trimmed, which is described on the [Flags](./flags.md#reading-flags-values) page.

A JSON number is read only when integer values are allowed, which is controlled by the `AllowIntegerValues` option on the [Options](./options.md) page. By default, a number token is an error.

## Writing Values

A value is written as its canonical token. The canonical token of an enum value is chosen in the following order.

1. The `[EnumMember]` value, when the enum value has one that is not empty.
2. The name of the enum value with the naming policy applied, when a [naming policy](./options.md#systemtextjson-options) is set.
3. The name of the enum value.

For `Comparison`, `Equal` is written as `"equal_to"` and `NotEqual` is written as `"NotEqual"`. An alias is never written.

A value that has no canonical token cannot be written. That is the case for a number that is not defined in an enum that does not support [flags](./flags.md), such as `(Comparison)5`. Writing it throws a `JsonException`.

## Errors

A failed read or write throws a `JsonException`. The following table shows the message for each failure, where `{enum}` is the name of the enum type without its namespace.

| Failure | Message |
| ------- | ------- |
| The token is an empty string | `Cannot convert null or empty string to {enum}.` |
| The token matches no enum value | `Unable to convert '{token}' to {enum}.` |
| The token is not a string, and integer values are not allowed | `Expected string for {enum}, got {token type}.` |
| The token is not a string or a number, and integer values are allowed | `Expected string or number for {enum}, got {token type}.` |
| The token is a number, and integer values are not allowed | `Numeric JSON tokens are not allowed for {enum}. Set AllowIntegerValues to true to enable.` |
| The value has no canonical token | `Cannot serialize value '{value}' of {enum}: no canonical representation available.` |

The messages for flags values and for integer values that are not defined are described on the [Flags](./flags.md#errors) and [Integers](./integers.md#errors) pages.

## Conflicting Tokens

The tokens of an enum are checked when the converter for the enum is created. When the converter is created by the [`FlexibleEnumConverterFactory`](./json-converter.md#registering-the-factory), that happens the first time the serializer converts the enum type. Matching ignores case, so two tokens that differ only in case are the same token. An `InvalidOperationException` is thrown for any of the following conflicts.

| Conflict | Message |
| -------- | ------- |
| Two enum values have the same canonical token | `Canonical token '{token}' maps to multiple enum values in {enum}.` |
| An alias is the canonical token of a different enum value | `Alias '{alias}' for {enum}.{member} conflicts with canonical token for a different member.` |
| A name, canonical token, or alias is used by more than one enum value | `Duplicate {token kind} '{token}' maps to multiple enum values in {enum}.` |
| An enum value has a numeric `[EnumMember]` value, and numeric values are disallowed | `Numeric EnumMember.Value '{value}' is not allowed for {enum}.{member}. Set DisallowNumericEnumMemberValues to false to permit this.` |

In the duplicate message, the token kind is `enum member name`, `canonical token`, or `alias`. The last conflict is controlled by the `DisallowNumericEnumMemberValues` option, which is described on the [Integers](./integers.md#numeric-enum-member-values) page.
