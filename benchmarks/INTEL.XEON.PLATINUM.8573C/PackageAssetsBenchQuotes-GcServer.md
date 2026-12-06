```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
INTEL XEON PLATINUM 8573C 2.99GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.2 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    33.74 ms |  1.00 |  33 |  986.3 |  674.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    15.78 ms |  0.47 |  33 | 2108.7 |  315.7 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    59.34 ms |  1.76 |  33 |  560.9 | 1186.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    34.76 ms |  1.03 |  33 |  957.6 |  695.1 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   666.77 ms |  1.00 | 665 |  998.5 |  666.8 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   317.22 ms |  0.48 | 665 | 2098.8 |  317.2 | 266.82 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,154.14 ms |  1.73 | 665 |  576.9 | 1154.1 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   668.54 ms |  1.00 | 665 |  995.9 |  668.5 | 261.35 MB |        1.00 |
