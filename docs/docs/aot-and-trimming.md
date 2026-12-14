---
sidebar_position: 3
---

# Trimming and AOT

This page describes how to use the converter in an application that is trimmed or compiled with native AOT. Both packages are marked as compatible with trimming and native AOT, with the exception of `FlexibleEnumConverterFactory`.

## The Factory

The [`FlexibleEnumConverterFactory`](./json-converter.md#registering-the-factory) creates a converter for each enum type when the serializer first needs it, so the enum types that it creates converters for are known only at run time. Creating them requires reflection and runtime code generation, which trimming and native AOT do not support. The constructors of `FlexibleEnumConverterFactory` are marked with `RequiresUnreferencedCode` and `RequiresDynamicCode`, so the compiler reports warnings IL2026 and IL3050 when code that is analyzed for trimming or AOT creates one.

An application that is trimmed or compiled with native AOT must register a `FlexibleEnumConverter<TEnum>` for each enum type instead.

## Registering Converters

A `FlexibleEnumConverter<TEnum>` is created for an enum type that is known when the application is compiled, so it requires neither reflection over unknown types nor runtime code generation. Add one to the `Converters` of the `JsonSerializerOptions` for each enum type, and pass those options to a source-generated `JsonSerializerContext`. The following example defines an enum, a type that has a property of that enum type, and a context for that type.

```csharp
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using FlexibleEnums;

public enum Comparison
{
    [EnumAlias("eq")]
    [EnumMember(Value = "equal_to")]
    Equal,

    [EnumAlias("neq")]
    NotEqual
}

public class Filter
{
    public Comparison Comparison { get; set; }
}

[JsonSerializable(typeof(Filter))]
public partial class FilterJsonContext : JsonSerializerContext
{
}
```

The following example registers the converter and uses the context.

```csharp
using System.Text.Json;
using FlexibleEnums.Json;

var options = new JsonSerializerOptions();
options.Converters.Add(new FlexibleEnumConverter<Comparison>());

var context = new FilterJsonContext(options);
var filter = JsonSerializer.Deserialize("{\"Comparison\":\"eq\"}", context.Filter);
```

An enum type that has no converter registered is converted by the default System.Text.Json enum converter, which does not resolve [aliases](./aliases.md). Register a converter for every enum type that must be converted by FlexibleEnums.

The converter keeps the public fields of each enum type that it is registered for when the application is trimmed. Those fields are what the converter reads for the names, `[EnumMember]` values, and aliases of the enum.

## Options for One Enum

The constructor of `FlexibleEnumConverter<TEnum>` takes a `FlexibleEnumConverterOptions`, which sets the options for that enum type. The options are described on the [Options](./options.md) page.

```csharp
options.Converters.Add(new FlexibleEnumConverter<Comparison>(new FlexibleEnumConverterOptions
{
    AllowIntegerValues = true
}));
```

## ASP.NET Core

An ASP.NET Core application that is compiled with native AOT, which is registered in the same way as described in [Registering in ASP.NET Core](./json-converter.md#registering-in-aspnet-core), adds the source-generated context to the type info resolvers of the serializer options. Add the converters to the same options. The following example is for minimal APIs, and it uses a `Filter` type and a `FilterJsonContext` that are the same as in the previous example.

```csharp
using FlexibleEnums.Json;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new FlexibleEnumConverter<Comparison>());
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, FilterJsonContext.Default);
});
```
