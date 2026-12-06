```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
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
| Sep______ | Asset | 50000   |  23.53 ms |  1.00 |  29 | 1236.1 |  470.6 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  10.26 ms |  0.44 |  29 | 2833.6 |  205.3 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  32.18 ms |  1.37 |  29 |  903.8 |  643.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  23.11 ms |  0.98 |  29 | 1258.7 |  462.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 464.71 ms |  1.00 | 581 | 1252.1 |  464.7 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 202.87 ms |  0.44 | 581 | 2868.3 |  202.9 | 269.81 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 639.21 ms |  1.38 | 581 |  910.3 |  639.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 465.66 ms |  1.00 | 581 | 1249.6 |  465.7 | 261.35 MB |        1.00 |
