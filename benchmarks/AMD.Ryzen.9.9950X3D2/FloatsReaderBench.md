```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 54.23 GB Available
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
| Sep______ | Row    | 25000 |    707.5 μs |  1.00 | 20 | 28721.0 |   28.3 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  1,648.8 μs |  2.33 | 20 | 12324.1 |   66.0 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,055.2 μs |  1.49 | 20 | 19257.2 |   42.2 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,137.0 μs |  1.00 | 20 | 17870.7 |   45.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  2,528.7 μs |  2.22 | 20 |  8035.6 |  101.1 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  1,545.6 μs |  1.36 | 20 | 13146.8 |   61.8 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 |  9,389.6 μs |  1.00 | 20 |  2164.1 |  375.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  1,536.8 μs |  0.16 | 20 | 13221.8 |   61.5 | 168.33 KB |       28.77 |
| Sylvan___ | Floats | 25000 | 33,808.7 μs |  3.60 | 20 |   601.0 | 1352.3 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 15,626.0 μs |  1.66 | 20 |  1300.4 |  625.0 |   6.09 KB |        1.04 |
