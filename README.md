# FlexibleEnums

Case-insensitive, alias-aware enum conversion for .NET.

FlexibleEnums reads .NET enums from member names in any case, from aliases declared with `[EnumAlias]`, and from values declared with `[EnumMember]`. It writes each value as a single canonical token, which is the `[EnumMember]` value when there is one and the member name otherwise.

Serializer support is provided by separate packages. System.Text.Json is supported today.

## Packages

The following table describes the packages.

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

## Limits

`FlexibleEnumConverterFactory` creates converters for enum types that are only known at run time, which requires reflection and runtime code generation. Trimming and native AOT do not support that, so an application that uses either must register `FlexibleEnumConverter<TEnum>` for each enum type instead.

The following example registers the converter for the `Comparison` enum from the previous example and uses it with a source-generated `JsonSerializerContext`. To set options for an enum, pass a `FlexibleEnumConverterOptions` to the converter's constructor.

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using FlexibleEnums.Json;

public class Filter
{
    public Comparison Comparison { get; set; }
}

[JsonSerializable(typeof(Filter))]
public partial class FilterJsonContext : JsonSerializerContext
{
}

var options = new JsonSerializerOptions();
options.Converters.Add(new FlexibleEnumConverter<Comparison>());

var context = new FilterJsonContext(options);
var filter = JsonSerializer.Deserialize("{\"Comparison\":\"eq\"}", context.Filter);
```

## Documentation

Full documentation is at https://scottoffen.github.io/lib-dotnet-flexible-enums.

## Community and Support

Start with the [documentation](https://scottoffen.github.io/lib-dotnet-flexible-enums). If it doesn't answer your question, [open an issue](https://github.com/scottoffen/lib-dotnet-flexible-enums/issues/new/choose) using the **Question** template. Bug reports and feature requests use their own templates.

## Contributing

We welcome contributions from the community! In order to ensure the best experience for everyone, before creating an issue or submitting a pull request, please see the [contributing guidelines](./.github/contributing.md) and the [code of conduct](./.github/code_of_conduct.md). Failure to adhere to these guidelines can result in significant delays in getting your contributions included in the project.

## Versioning

We use [SemVer](http://semver.org/) for versioning. For the versions available, see the [tags on this repository](https://github.com/scottoffen/lib-dotnet-flexible-enums/releases).

## Test Coverage

You can generate and open a test coverage report by running the following command in the project root:

```bash
pwsh ./test-coverage.ps1
```

> [!NOTE]
> This is a [Powershell](https://learn.microsoft.com/en-us/powershell/) script. You must have Powershell installed to run this command.

## License

FlexibleEnums is dual-licensed under the [MIT License](LICENSE-MIT) and the [Apache License 2.0](LICENSE-APACHE). You may use it under either license.
