```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.02 GB Available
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
| Sep______ | Row    | 25000 |  3.541 ms |  1.00 | 20 | 5738.4 |  141.6 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.220 ms |  6.56 | 20 |  875.1 |  928.8 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.340 ms |  2.36 | 20 | 2436.4 |  333.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.756 ms |  1.00 | 20 | 4272.4 |  190.2 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.020 ms |  5.48 | 20 |  780.9 | 1040.8 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.705 ms |  2.04 | 20 | 2093.7 |  388.2 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.456 ms |  1.00 | 20 |  947.1 |  858.2 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.502 ms |  0.30 | 20 | 3125.0 |  260.1 |   55.4 KB |        9.47 |
| Sylvan___ | Floats | 25000 | 89.215 ms |  4.16 | 20 |  227.8 | 3568.6 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.656 ms |  1.80 | 20 |  525.7 | 1546.2 |   6.09 KB |        1.04 |
