```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
INTEL XEON PLATINUM 8573C 2.30GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.55 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  31.33 ms |  1.00 |  29 |  931.6 |  626.5 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  14.64 ms |  0.47 |  29 | 1993.0 |  292.8 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  42.37 ms |  1.35 |  29 |  688.7 |  847.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  32.81 ms |  1.05 |  29 |  889.5 |  656.1 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 621.09 ms |  1.00 | 583 |  939.9 |  621.1 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 290.12 ms |  0.47 | 583 | 2012.2 |  290.1 | 270.14 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 811.75 ms |  1.31 | 583 |  719.2 |  811.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 643.10 ms |  1.04 | 583 |  907.8 |  643.1 | 261.35 MB |        1.00 |
