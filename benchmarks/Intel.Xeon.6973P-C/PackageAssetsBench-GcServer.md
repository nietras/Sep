```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6973P-C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.15 GB Available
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
| Sep______ | Asset | 50000   |  24.94 ms |  1.00 |  29 | 1166.4 |  498.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  11.22 ms |  0.45 |  29 | 2592.7 |  224.4 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  34.36 ms |  1.38 |  29 |  846.5 |  687.2 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  26.05 ms |  1.04 |  29 | 1116.6 |  521.0 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 502.15 ms |  1.00 | 581 | 1158.8 |  502.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 231.69 ms |  0.46 | 581 | 2511.5 |  231.7 | 269.24 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 683.80 ms |  1.36 | 581 |  851.0 |  683.8 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 511.32 ms |  1.02 | 581 | 1138.0 |  511.3 | 261.35 MB |        1.00 |
