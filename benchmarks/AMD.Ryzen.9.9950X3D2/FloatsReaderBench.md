```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 42.74 GB Available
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
| Sep______ | Row    | 25000 |    812.6 μs |  1.00 | 20 | 25004.4 |   32.5 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  1,712.3 μs |  2.11 | 20 | 11866.7 |   68.5 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,070.8 μs |  1.32 | 20 | 18975.6 |   42.8 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,262.2 μs |  1.00 | 20 | 16099.1 |   50.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  2,597.5 μs |  2.06 | 20 |  7822.9 |  103.9 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  1,576.7 μs |  1.25 | 20 | 12887.8 |   63.1 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 |  9,476.9 μs |  1.00 | 20 |  2144.1 |  379.1 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  1,643.1 μs |  0.17 | 20 | 12367.1 |   65.7 | 167.63 KB |       28.65 |
| Sylvan___ | Floats | 25000 | 34,316.0 μs |  3.62 | 20 |   592.1 | 1372.6 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 15,893.8 μs |  1.68 | 20 |  1278.5 |  635.8 |   6.09 KB |        1.04 |
