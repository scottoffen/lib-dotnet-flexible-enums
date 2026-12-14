---
sidebar_position: 5
---

# Aliases

This page describes how to declare aliases for an enum value with `[EnumAlias]` and how aliases are matched. An alias is an extra token that resolves to an enum value. It does not change the token that is written for the value.

## Declaring Aliases

The `[EnumAlias]` attribute is in the `FlexibleEnums` package, in the `FlexibleEnums` namespace. It takes the alias as a string, and it can be applied more than once to the same enum value. The following enum declares one alias for `InProgress` and two for `Complete`.

```csharp
using FlexibleEnums;

public enum Status
{
    Pending,

    [EnumAlias("in-progress")]
    InProgress,

    [EnumAlias("done")]
    [EnumAlias("finished")]
    Complete
}
```

An alias is a string, so it can contain characters that are not allowed in the name of an enum value, such as the hyphen in `"in-progress"`.

## Matching Aliases

An alias is compared in the same way as a name, so the comparison ignores case. The following table shows the tokens that resolve to each value of `Status`.

| Token | Resolves to |
| ----- | ----------- |
| `"Pending"`, `"pending"` | `Pending` |
| `"InProgress"`, `"in-progress"`, `"IN-PROGRESS"` | `InProgress` |
| `"Complete"`, `"done"`, `"Finished"` | `Complete` |

An alias is used only to resolve a token. `Complete` is written as `"Complete"`, not as one of its aliases. To write a different token, use an `[EnumMember]` value, which is described on the [Reading and Writing](./reading-and-writing.md#writing-values) page.

Each part of a flags value is resolved in the same way, so an alias can be used in a [flags value](./flags.md#reading-flags-values).

## Conflicts

An alias must not be the same token as the name, the canonical token, or an alias of a different enum value. Because matching ignores case, `"Done"` and `"done"` are the same alias. Declaring the same alias more than once on the same enum value, or declaring an alias that is the same as the name of that enum value, is not a conflict.

A conflict throws an `InvalidOperationException` when the converter for the enum is created. The messages are listed under [Conflicting Tokens](./reading-and-writing.md#conflicting-tokens).
