```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 39.34 GB Available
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
| Sep______ | Row    | 25000 |    721.8 μs |  1.00 | 20 | 28152.7 |   28.9 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  1,673.3 μs |  2.32 | 20 | 12143.4 |   66.9 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,100.8 μs |  1.53 | 20 | 18459.8 |   44.0 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,147.5 μs |  1.00 | 20 | 17708.2 |   45.9 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  2,610.8 μs |  2.28 | 20 |  7783.1 |  104.4 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  1,588.3 μs |  1.38 | 20 | 12793.5 |   63.5 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 |  9,495.0 μs |  1.00 | 20 |  2140.0 |  379.8 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  1,543.2 μs |  0.16 | 20 | 13167.5 |   61.7 |  168.4 KB |       28.78 |
| Sylvan___ | Floats | 25000 | 34,491.9 μs |  3.63 | 20 |   589.1 | 1379.7 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 15,618.1 μs |  1.64 | 20 |  1301.0 |  624.7 |   6.09 KB |        1.04 |
