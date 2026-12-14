# FlexibleEnums

Case-insensitive, alias-aware enum conversion for .NET.

FlexibleEnums contains the `[EnumAlias]` attribute and the options that serializer packages share. It has no serializer dependency, so a project that defines enums can reference it without referencing a serializer.

## Serializer Packages

A serializer package reads and writes the enums. The following table lists the available packages.

| Package | Serializer |
| ------- | ---------- |
| `FlexibleEnums.Json` | System.Text.Json |

## Example

The following example declares an alias and a canonical value on an enum. A serializer package reads `"eq"`, `"EQ"`, and `"equal_to"` as `Comparison.Equal`, and writes `Comparison.Equal` as `"equal_to"`.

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

Full documentation is at https://scottoffen.github.io/lib-dotnet-flexible-enums.
