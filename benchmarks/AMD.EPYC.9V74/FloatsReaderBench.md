```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.26 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.008 ms |  1.00 | 20 | 10095.2 |   80.3 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.176 ms |  1.58 | 20 |  6381.9 |  127.1 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.751 ms |  1.37 | 20 |  7368.0 |  110.1 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  2.872 ms |  1.00 | 20 |  7057.9 |  114.9 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.301 ms |  1.85 | 20 |  3824.0 |  212.1 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.789 ms |  1.32 | 20 |  5350.4 |  151.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 18.666 ms |  1.00 | 20 |  1086.1 |  746.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.576 ms |  0.41 | 20 |  2675.7 |  303.1 |  53.22 KB |        9.09 |
| Sylvan___ | Floats | 25000 | 59.320 ms |  3.18 | 20 |   341.7 | 2372.8 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 27.295 ms |  1.46 | 20 |   742.7 | 1091.8 |   6.09 KB |        1.04 |
