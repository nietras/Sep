```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.59 GB Available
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
| Sep______ | Asset | 50000   |    32.47 ms |  1.00 |  29 |  895.8 |  649.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.07 ms |  0.37 |  29 | 2410.7 |  241.3 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.18 ms |  1.67 |  29 |  536.8 | 1083.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    41.90 ms |  1.29 |  29 |  694.2 |  838.0 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   655.88 ms |  1.00 | 581 |  887.2 |  655.9 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   217.21 ms |  0.33 | 581 | 2678.8 |  217.2 | 266.37 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,085.84 ms |  1.66 | 581 |  535.9 | 1085.8 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   830.12 ms |  1.27 | 581 |  701.0 |  830.1 | 261.35 MB |        1.00 |
