```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 38.64 GB Available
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
| Sep______ | Row    | 25000 |    722.4 μs |  1.00 | 20 | 28128.9 |   28.9 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  1,675.1 μs |  2.32 | 20 | 12130.4 |   67.0 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,090.0 μs |  1.51 | 20 | 18642.4 |   43.6 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,147.2 μs |  1.00 | 20 | 17712.6 |   45.9 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  2,587.5 μs |  2.26 | 20 |  7853.1 |  103.5 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  1,574.8 μs |  1.37 | 20 | 12903.4 |   63.0 |    4.3 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 |  9,726.7 μs |  1.00 | 20 |  2089.1 |  389.1 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  1,525.9 μs |  0.16 | 20 | 13316.5 |   61.0 | 168.35 KB |       28.77 |
| Sylvan___ | Floats | 25000 | 33,720.0 μs |  3.47 | 20 |   602.6 | 1348.8 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 15,911.9 μs |  1.64 | 20 |  1277.0 |  636.5 |   6.09 KB |        1.04 |
