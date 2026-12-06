```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.62 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    32.82 ms |  1.00 |  29 |  886.3 |  656.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.33 ms |  0.38 |  29 | 2358.4 |  246.7 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.24 ms |  1.65 |  29 |  536.3 | 1084.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    41.81 ms |  1.27 |  29 |  695.7 |  836.2 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   660.52 ms |  1.00 | 581 |  880.9 |  660.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   217.70 ms |  0.33 | 581 | 2672.8 |  217.7 | 267.76 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,086.32 ms |  1.64 | 581 |  535.6 | 1086.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   828.87 ms |  1.25 | 581 |  702.0 |  828.9 | 261.35 MB |        1.00 |
