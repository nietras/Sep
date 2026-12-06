```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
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
| Sep______ | Asset | 50000   |  26.07 ms |  1.00 |  29 | 1119.2 |  521.5 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  14.79 ms |  0.57 |  29 | 1973.0 |  295.8 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  34.43 ms |  1.33 |  29 |  847.6 |  688.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  31.36 ms |  1.21 |  29 |  930.4 |  627.3 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 539.17 ms |  1.00 | 583 | 1082.8 |  539.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 308.62 ms |  0.57 | 583 | 1891.6 |  308.6 | 271.19 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 704.36 ms |  1.31 | 583 |  828.8 |  704.4 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 628.61 ms |  1.17 | 583 |  928.7 |  628.6 | 261.35 MB |        1.00 |
