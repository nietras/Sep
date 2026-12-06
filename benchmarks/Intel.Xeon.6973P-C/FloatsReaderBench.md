```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6973P-C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.15 GB Available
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
| Sep______ | Row    | 25000 |  1.871 ms |  1.00 | 20 | 10833.6 |   74.8 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.224 ms |  1.72 | 20 |  6287.0 |  129.0 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.684 ms |  1.43 | 20 |  7552.3 |  107.4 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  2.917 ms |  1.00 | 20 |  6950.8 |  116.7 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.358 ms |  1.84 | 20 |  3783.6 |  214.3 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.827 ms |  1.31 | 20 |  5297.2 |  153.1 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 18.007 ms |  1.00 | 20 |  1125.8 |  720.3 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.838 ms |  0.44 | 20 |  2586.4 |  313.5 |   54.4 KB |        9.30 |
| Sylvan___ | Floats | 25000 | 60.290 ms |  3.35 | 20 |   336.2 | 2411.6 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 30.151 ms |  1.67 | 20 |   672.3 | 1206.1 |   6.09 KB |        1.04 |
