```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    30.88 ms |  1.00 |  33 | 1080.8 |  617.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.77 ms |  0.54 |  33 | 1990.5 |  335.4 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    49.79 ms |  1.62 |  33 |  670.3 |  995.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    36.52 ms |  1.19 |  33 |  913.9 |  730.4 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   646.16 ms |  1.00 | 667 | 1033.3 |  646.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   349.70 ms |  0.54 | 667 | 1909.4 |  349.7 | 266.03 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,023.73 ms |  1.58 | 667 |  652.2 | 1023.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   759.02 ms |  1.17 | 667 |  879.7 |  759.0 | 261.35 MB |        1.00 |
