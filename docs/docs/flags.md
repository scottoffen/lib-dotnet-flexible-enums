---
sidebar_position: 6
---

# Flags

This page describes how an enum that combines values is read and written as a single string, such as `"Read, Execute"`. The examples use the following enum.

```csharp
using System;
using FlexibleEnums;

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    ReadWrite = Read | Write,

    [EnumAlias("exec")]
    Execute = 4
}
```

## Enabling Flags Support

Flags support is on for an enum that has the `[Flags]` attribute. To use it for an enum that does not have the attribute, set the `SupportFlags` option to `true`, which is described on the [Options](./options.md) page. When flags support is off for an enum, a token that contains a separator is not split, and it resolves only when it matches a name, an `[EnumMember]` value, or an [alias](./aliases.md) exactly.

## Reading Flags Values

A string token is first compared to the names, `[EnumMember]` values, and aliases of the enum, in the same way as for any other enum. When no match is found and the token contains the separator, the token is split at each separator and the combination of the parts is the result. The separator is a comma followed by a space by default. The token is split at the separator without its leading and trailing whitespace, so the default separator splits a token at each comma, whether or not a space follows it. Each part is trimmed, and a part that is empty is skipped. A separator that consists only of whitespace is used as it is. The separator can be changed with the `FlagsSeparator` option on the [Options](./options.md) page.

The following table shows the tokens that resolve to a combination of values of `Permissions`.

| Token | Resolves to |
| ----- | ----------- |
| `"ReadWrite"` | `Read \| Write`, because it matches the name of `ReadWrite` |
| `"Read, Write"` | `Read \| Write` |
| `"Read,Write"` | `Read \| Write` |
| `"read, EXEC"` | `Read \| Execute` |
| `"Read,Write,exec"` | `Read \| Write \| Execute` |

Each part is resolved in the same way as a token that is not split, so the comparison ignores case, and a part can be a name, an `[EnumMember]` value, or an [alias](./aliases.md). When the `AllowIntegerValues` option on the [Options](./options.md) page is `true`, a part can also be a number, as in `"Read, 4"`. Numbers are described on the [Integers](./integers.md) page.

## Writing Flags Values

A value that is the same as one of the enum values is written as the canonical token of that enum value. Any other value is written as the canonical tokens of the enum values that it contains, joined with the separator. The tokens are in ascending numeric order, and an enum value that has more than one flag set, such as `ReadWrite`, is used in place of the flags that it contains when the value contains all of them.

The following table shows the tokens that are written for values of `Permissions`.

| Value | Written as |
| ----- | ---------- |
| `Permissions.None` | `"None"` |
| `Permissions.Read \| Permissions.Write` | `"ReadWrite"` |
| `Permissions.Read \| Permissions.Execute` | `"Read, Execute"` |
| `Permissions.Read \| Permissions.Write \| Permissions.Execute` | `"ReadWrite, Execute"` |

A value that contains bits that no enum value defines is written as the tokens for the bits that are defined, followed by the number for the remaining bits, as in `"Read, 8"`. This happens only when the `AllowIntegerValues` option on the [Options](./options.md) page is `true`. When it is `false`, the value cannot be written. A value of zero is written as the canonical token of the enum value that is zero, when the enum has one. When the enum has no enum value that is zero, a value of zero is written as `"0"` when the `AllowIntegerValues` option is `true`, and it cannot be written when the option is `false`.

A token that has a number for undefined bits can be read again only when the `AllowIntegerValues` option is `true` and the `RequireDefinedValuesForIntegers` option is `false`, which are both on the [Options](./options.md) page.

## Errors

A failed read or write throws a `JsonException`. The following table shows the messages that are specific to flags, where `{enum}` is the name of the enum type without its namespace. The other messages are listed on the [Reading and Writing](./reading-and-writing.md#errors) page.

| Failure | Message |
| ------- | ------- |
| A part of the token matches no enum value | `Unable to convert flag '{part}' to {enum}.` |
| A number contains bits that no enum value defines | `Value '{value}' contains undefined bits for flags enum {enum}.` |
