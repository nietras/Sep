```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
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
| Sep______ | Row    | 25000 |  1.751 ms |  1.00 | 20 | 11578.9 |   70.0 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  2.962 ms |  1.69 | 20 |  6843.9 |  118.5 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.316 ms |  1.32 | 20 |  8751.6 |   92.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  2.736 ms |  1.00 | 20 |  7409.8 |  109.4 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  4.856 ms |  1.78 | 20 |  4174.4 |  194.3 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.393 ms |  1.24 | 20 |  5974.8 |  135.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 16.800 ms |  1.00 | 20 |  1206.7 |  672.0 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.296 ms |  0.43 | 20 |  2778.6 |  291.8 |  54.51 KB |        9.32 |
| Sylvan___ | Floats | 25000 | 55.645 ms |  3.31 | 20 |   364.3 | 2225.8 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 26.606 ms |  1.58 | 20 |   761.9 | 1064.2 |   6.09 KB |        1.04 |
