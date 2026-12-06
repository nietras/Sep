```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-V3, 4 physical cores
Memory: 15.57 GB Total, 11.61 GB Available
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
| Sep______ | Row    | 25000 |  2.922 ms |  1.00 | 20 | 6936.6 |  116.9 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 17.702 ms |  6.06 | 20 | 1145.2 |  708.1 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  6.364 ms |  2.18 | 20 | 3185.6 |  254.5 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.946 ms |  1.00 | 20 | 5137.1 |  157.8 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 19.810 ms |  5.02 | 20 | 1023.3 |  792.4 |  16.55 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  7.367 ms |  1.87 | 20 | 2751.8 |  294.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 16.695 ms |  1.00 | 20 | 1214.3 |  667.8 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  4.919 ms |  0.29 | 20 | 4120.9 |  196.8 |  54.49 KB |        9.31 |
| Sylvan___ | Floats | 25000 | 71.851 ms |  4.30 | 20 |  282.1 | 2874.1 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 34.022 ms |  2.04 | 20 |  595.8 | 1360.9 |   6.09 KB |        1.04 |
