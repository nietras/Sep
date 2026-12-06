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
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  27.58 ms |  1.00 |  29 | 1054.5 |  551.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  13.39 ms |  0.49 |  29 | 2171.7 |  267.9 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  39.85 ms |  1.44 |  29 |  730.0 |  796.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  28.94 ms |  1.05 |  29 | 1005.1 |  578.8 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 580.83 ms |  1.00 | 581 | 1001.8 |  580.8 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 272.78 ms |  0.47 | 581 | 2133.2 |  272.8 | 269.53 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 799.66 ms |  1.38 | 581 |  727.7 |  799.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 601.59 ms |  1.04 | 581 |  967.2 |  601.6 | 261.35 MB |        1.00 |
