```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 11.99 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  3.879 ms |  1.00 | 20 | 5237.9 |  155.2 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.250 ms |  6.00 | 20 |  874.0 |  930.0 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.496 ms |  2.19 | 20 | 2391.7 |  339.8 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.942 ms |  1.00 | 20 | 4111.8 |  197.7 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.283 ms |  5.32 | 20 |  773.1 | 1051.3 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.594 ms |  1.94 | 20 | 2118.1 |  383.7 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.062 ms |  1.00 | 20 |  964.8 |  842.5 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.433 ms |  0.31 | 20 | 3158.7 |  257.3 |  55.73 KB |        9.52 |
| Sylvan___ | Floats | 25000 | 89.352 ms |  4.24 | 20 |  227.4 | 3574.1 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.626 ms |  1.83 | 20 |  526.1 | 1545.0 |   6.09 KB |        1.04 |
