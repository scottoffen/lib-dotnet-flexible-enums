---
sidebar_position: 2
---

# Json Converter

This page describes how to register the System.Text.Json converter in a console application and in an ASP.NET Core application, and how to apply it to a single enum or property. The `FlexibleEnums.Json` package contains the `FlexibleEnumConverterFactory` and `FlexibleEnumConverter<TEnum>` classes. The examples use the following enums.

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

public enum Status
{
    Pending,

    [EnumAlias("done")]
    Complete
}
```

## Registrations

The following table describes the ways to register the converter.

| Registration | Applies to | Options |
| ------------ | ---------- | ------- |
| Add `FlexibleEnumConverterFactory` to the converters of a `JsonSerializerOptions` | Every enum type | The same options for every enum type |
| Add a `FlexibleEnumConverter<TEnum>` to the converters of a `JsonSerializerOptions` | One enum type | Options for that enum type |
| Apply `[JsonConverter(typeof(FlexibleEnumConverter<TEnum>))]` | One enum type or one property | The default options |

## Registering the Factory

Add the factory to the `Converters` of the `JsonSerializerOptions` that you serialize with. A property of a nullable enum type, such as `Comparison?`, is converted by the same factory.

```csharp
using System.Text.Json;
using FlexibleEnums.Json;

var options = new JsonSerializerOptions();
options.Converters.Add(new FlexibleEnumConverterFactory());

var comparison = JsonSerializer.Deserialize<Comparison>("\"eq\"", options);  // Comparison.Equal
```

To set options for every enum type, pass a `FlexibleEnumConverterOptions` to the constructor of the factory. The options are described on the [Options](./options.md) page.

The tokens that are resolved and written are described on the [Reading and Writing](./reading-and-writing.md) page. The factory is not compatible with trimming or native AOT, which is described on the [Trimming and AOT](./aot-and-trimming.md) page.

## Registering in ASP.NET Core

ASP.NET Core uses its own `JsonSerializerOptions` to read request bodies and write responses, so the factory must be added to those options instead of to an instance that you create. Minimal APIs and MVC controllers have separate options, and each is configured when the services are registered.

The following example registers the factory for minimal APIs.

```csharp
using FlexibleEnums.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new FlexibleEnumConverterFactory());
});
```

The following example registers the factory for MVC controllers.

```csharp
using FlexibleEnums.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new FlexibleEnumConverterFactory());
});
```

An application that uses both must register the factory in both places.

## Using IPostConfigureOptions

A class that implements `IPostConfigureOptions<TOptions>` can add the factory instead of a callback. The `PostConfigure` method of the class runs after every `Configure` callback for the same options type. The options types for minimal APIs and MVC are both named `JsonOptions`, so put each class in its own file, or qualify the type names.

The following example creates the class for minimal APIs.

```csharp
using FlexibleEnums.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

public class FlexibleEnumHttpJsonOptionsSetup : IPostConfigureOptions<JsonOptions>
{
    public void PostConfigure(string? name, JsonOptions options)
    {
        options.SerializerOptions.Converters.Add(new FlexibleEnumConverterFactory());
    }
}
```

The following example registers the class for minimal APIs.

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureOptions<FlexibleEnumHttpJsonOptionsSetup>();
```

The following example creates the class for MVC controllers.

```csharp
using FlexibleEnums.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

public class FlexibleEnumMvcJsonOptionsSetup : IPostConfigureOptions<JsonOptions>
{
    public void PostConfigure(string? name, JsonOptions options)
    {
        options.JsonSerializerOptions.Converters.Add(new FlexibleEnumConverterFactory());
    }
}
```

The following example registers the class for MVC controllers.

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.ConfigureOptions<FlexibleEnumMvcJsonOptionsSetup>();
```

## Options for One Enum

The factory applies one set of options to every enum type. To use different options for an enum type, add a `FlexibleEnumConverter<TEnum>` that has those options to the `Converters` before the factory.

```csharp
using System.Text.Json;
using FlexibleEnums.Json;

var options = new JsonSerializerOptions();

options.Converters.Add(new FlexibleEnumConverter<Status>(new FlexibleEnumConverterOptions
{
    AllowIntegerValues = true
}));

options.Converters.Add(new FlexibleEnumConverterFactory());
```

System.Text.Json uses the first converter in the list that can convert a type. In the previous example, `Status` is converted by the converter that allows integer values, and every other enum type is converted by the factory, which uses the default options. When the factory is added first, it converts every enum type and the converter for `Status` is not used.

## Applying the Converter to a Type or Property

The `[JsonConverter]` attribute applies the converter to an enum type or to a property, without any registration.

```csharp
using System.Text.Json.Serialization;
using FlexibleEnums;
using FlexibleEnums.Json;

[JsonConverter(typeof(FlexibleEnumConverter<Mode>))]
public enum Mode
{
    Fast,

    [EnumAlias("slow")]
    Careful
}

public class Filter
{
    [JsonConverter(typeof(FlexibleEnumConverter<Status>))]
    public Status Status { get; set; }
}
```

The attribute creates the converter with the default options, so it cannot be used to set other options. To use other options for an enum type, add a `FlexibleEnumConverter<TEnum>` that has those options to the `Converters`, as described in the previous section.
