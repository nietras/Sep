```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.26GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.28 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean        | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |------------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |    958.6 μs |  1.00 | 20 | 21147.9 |   38.3 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  2,160.3 μs |  2.25 | 20 |  9383.9 |   86.4 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,458.0 μs |  1.52 | 20 | 13903.9 |   58.3 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,588.4 μs |  1.00 | 20 | 12762.3 |   63.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  3,306.2 μs |  2.08 | 20 |  6131.5 |  132.2 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  2,164.0 μs |  1.36 | 20 |  9367.8 |   86.6 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 13,585.2 μs |  1.00 | 20 |  1492.2 |  543.4 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  5,525.5 μs |  0.41 | 20 |  3668.8 |  221.0 |     62 KB |       10.60 |
| Sylvan___ | Floats | 25000 | 41,438.9 μs |  3.05 | 20 |   489.2 | 1657.6 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 20,626.1 μs |  1.52 | 20 |   982.8 |  825.0 |   6.09 KB |        1.04 |
