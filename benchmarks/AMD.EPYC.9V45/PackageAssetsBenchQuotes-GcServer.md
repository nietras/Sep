```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.26GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.28 GB Available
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
| Sep______ | Asset | 50000   |  22.47 ms |  1.00 |  33 | 1481.5 |  449.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  11.43 ms |  0.51 |  33 | 2912.3 |  228.6 |  13.57 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  39.16 ms |  1.75 |  33 |  850.0 |  783.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  26.31 ms |  1.18 |  33 | 1264.9 |  526.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 443.60 ms |  1.00 | 665 | 1500.9 |  443.6 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 243.80 ms |  0.55 | 665 | 2730.9 |  243.8 | 267.18 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 772.22 ms |  1.74 | 665 |  862.2 |  772.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 508.35 ms |  1.15 | 665 | 1309.7 |  508.4 | 261.35 MB |        1.00 |
