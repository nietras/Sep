```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.07 GB Available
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
| Sep______ | Asset | 50000   |    32.98 ms |  1.00 |  29 |  882.0 |  659.5 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    23.27 ms |  0.72 |  29 | 1249.8 |  465.4 |  13.67 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    74.57 ms |  2.30 |  29 |  390.1 | 1491.3 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    41.28 ms |  1.27 |  29 |  704.6 |  825.7 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   713.30 ms |  1.00 | 581 |  815.7 |  713.3 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   228.48 ms |  0.32 | 581 | 2546.7 |  228.5 | 269.57 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 1,567.25 ms |  2.21 | 581 |  371.3 | 1567.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   753.67 ms |  1.06 | 581 |  772.1 |  753.7 | 261.35 MB |        1.00 |
