```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.62 GB Available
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
| Sep______ | Row    | 25000 |  3.642 ms |  1.00 | 20 | 5566.3 |  145.7 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.278 ms |  6.39 | 20 |  870.9 |  931.1 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.355 ms |  2.29 | 20 | 2426.4 |  334.2 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.888 ms |  1.00 | 20 | 4147.5 |  195.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.015 ms |  5.33 | 20 |  779.2 | 1040.6 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.375 ms |  1.92 | 20 | 2162.4 |  375.0 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 20.761 ms |  1.00 | 20 |  976.5 |  830.4 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.528 ms |  0.31 | 20 | 3105.5 |  261.1 |  52.76 KB |        9.02 |
| Sylvan___ | Floats | 25000 | 89.614 ms |  4.32 | 20 |  226.2 | 3584.5 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.288 ms |  1.84 | 20 |  529.5 | 1531.5 |   6.09 KB |        1.04 |
