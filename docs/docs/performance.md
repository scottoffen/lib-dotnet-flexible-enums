---
sidebar_position: 9
---

# Performance

This page compares `FlexibleEnumConverter<TEnum>` with the `JsonStringEnumConverter<TEnum>` class that is built into System.Text.Json, and describes how the comparison was measured. The results cover the time to read and write an enum value, the memory that each operation allocates, and the cost of the first use of an enum type.

## Test Setup

The benchmarks are in the [FlexibleEnums.Benchmarks](https://github.com/scottoffen/lib-dotnet-flexible-enums/tree/main/src/FlexibleEnums.Benchmarks) project and use BenchmarkDotNet 0.15.8. The results on this page were run on an Intel Core i9-14900HX under Windows 11, with .NET 10.0.16 on x64 RyuJIT. Times on a different machine will differ, so compare the ratios and not the nanosecond values.

Each benchmark calls the `Read` or `Write` method of a converter directly, so the results do not include the overhead of `JsonSerializer`. The built-in `JsonStringEnumConverter<TEnum>` is a converter factory, so the benchmarks call the converter that it creates. The benchmarks use three enums that have no attributes, with 3, 20, and 200 values. Each benchmark reads or writes the last value of the enum.

## Reading and Writing

The following table lists the mean time of each operation for both converters. The ratio is the time of `FlexibleEnumConverter<TEnum>` divided by the time of `JsonStringEnumConverter<TEnum>`, so a ratio below 1 means that `FlexibleEnumConverter<TEnum>` took less time. The different case reads use the name in upper case, and the naming policy writes use `JsonNamingPolicy.SnakeCaseLower` for both converters.

| Operation | Enum values | JsonStringEnumConverter | FlexibleEnumConverter | Ratio |
| --------- | ----------- | ----------------------- | --------------------- | ----- |
| Read, exact name | 3 | 34.1 ns | 31.3 ns | 0.92 |
| Read, exact name | 20 | 34.1 ns | 35.5 ns | 1.04 |
| Read, exact name | 200 | 33.0 ns | 36.4 ns | 1.10 |
| Read, different case | 3 | 33.8 ns | 31.2 ns | 0.93 |
| Read, different case | 20 | 32.6 ns | 35.9 ns | 1.10 |
| Read, different case | 200 | 4,944.7 ns | 38.7 ns | 0.008 |
| Write, name | 3 | 16.4 ns | 20.5 ns | 1.25 |
| Write, name | 20 | 21.7 ns | 21.1 ns | 0.97 |
| Write, name | 200 | 21.9 ns | 21.0 ns | 0.96 |
| Write, naming policy | 3 | 15.3 ns | 20.2 ns | 1.32 |
| Write, naming policy | 20 | 21.1 ns | 21.3 ns | 1.01 |
| Write, naming policy | 200 | 21.5 ns | 20.9 ns | 0.97 |

A token that matches an enum name exactly takes between 0.92 and 1.10 times as long to read as it does with the built-in converter. The read time of `FlexibleEnumConverter<TEnum>` is 31 to 39 ns for every enum size and case in the table.

The read time of the built-in converter for a token with a different case is 33.8 ns for 3 values and 32.6 ns for 20 values, and increases to 4,944.7 ns for 200 values. The benchmarks do not include an enum between 20 and 200 values, so they do not show where the increase starts.

A write takes between 0.96 and 1.01 times as long as the built-in converter for enums with 20 and 200 values. For the enum with 3 values, the built-in converter wrote faster than it did for the larger enums, and `FlexibleEnumConverter<TEnum>` took 1.25 to 1.32 times as long. The cause of the difference was not investigated.

## Allocations

Neither converter allocated memory in any of the read and write benchmarks. Those benchmarks read tokens that match an enum name and write defined values. Reading a list of flags values and creating the message for a failed read both create strings, and these cases were not benchmarked.

## First Use

`FlexibleEnumConverter<TEnum>` reads the attributes of an enum type with reflection and builds its lookup tables the first time that it is created for that enum type. The following table lists the mean time to create a converter and read one value in a new process. Each result is the mean of 20 processes and includes JIT compilation.

| Enum values | JsonStringEnumConverter | FlexibleEnumConverter |
| ----------- | ----------------------- | --------------------- |
| 3 | 8.3 ms | 14.4 ms |
| 20 | 8.6 ms | 15.9 ms |
| 200 | 9.0 ms | 15.9 ms |

`FlexibleEnumConverter<TEnum>` took 6.1 to 7.4 ms longer than the built-in converter, and the difference did not change with the number of enum values. The benchmarks do not divide the time among reflection, building the lookup tables, and JIT compilation.

## Cases Not Measured

The results on this page do not cover the following cases.

- Flags values, integers, aliases, and `EnumMember` values. The built-in converter does not support aliases, so there is nothing to compare for them.
- Serializing and deserializing whole objects with `JsonSerializer`.
- Target frameworks other than .NET 10. Before .NET 9, the converter reads each string token with `Utf8JsonReader.GetString()`, which allocates a string.
- Applications that are trimmed or compiled with native AOT.
- Other machines and operating systems.

## Running the Benchmarks

Run the following command from the root of the repository to run every benchmark. The `--filter` argument takes a BenchmarkDotNet filter, such as `*ReadWriteBenchmarks*` to run only the read and write benchmarks.

```bash
dotnet run -c Release --project src/FlexibleEnums.Benchmarks -- --filter "*"
```

The Benchmarks workflow in the repository runs the same project on a GitHub-hosted runner when it is started manually. Its inputs are the filter, the number of times to repeat the run, and the operating system of the runner.
