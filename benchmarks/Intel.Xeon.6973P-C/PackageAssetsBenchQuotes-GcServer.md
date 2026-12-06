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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  28.40 ms |  1.00 |  33 | 1171.8 |  568.1 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  13.13 ms |  0.46 |  33 | 2534.8 |  262.6 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  50.05 ms |  1.76 |  33 |  665.0 | 1001.0 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  30.36 ms |  1.07 |  33 | 1096.2 |  607.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 573.10 ms |  1.00 | 665 | 1161.7 |  573.1 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 274.99 ms |  0.48 | 665 | 2421.1 |  275.0 | 267.72 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 994.62 ms |  1.74 | 665 |  669.4 |  994.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 578.43 ms |  1.01 | 665 | 1151.0 |  578.4 | 261.35 MB |        1.00 |
