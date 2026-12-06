```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
INTEL XEON PLATINUM 8573C 2.99GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.2 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.166 ms |  1.00 | 20 | 9357.3 |   86.7 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.610 ms |  1.67 | 20 | 5615.1 |  144.4 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.813 ms |  1.30 | 20 | 7207.4 |  112.5 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.167 ms |  1.00 | 20 | 6401.3 |  126.7 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.727 ms |  1.81 | 20 | 3539.4 |  229.1 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.957 ms |  1.25 | 20 | 5123.2 |  158.3 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 20.553 ms |  1.00 | 20 |  986.4 |  822.1 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  9.299 ms |  0.45 | 20 | 2180.1 |  371.9 |  54.11 KB |        9.25 |
| Sylvan___ | Floats | 25000 | 69.918 ms |  3.40 | 20 |  289.9 | 2796.7 |  18.62 KB |        3.18 |
| CsvHelper | Floats | 25000 | 34.198 ms |  1.66 | 20 |  592.8 | 1367.9 |   6.09 KB |        1.04 |
