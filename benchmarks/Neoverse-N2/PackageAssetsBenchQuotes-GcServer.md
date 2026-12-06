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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.22 ms |  1.00 |  33 |  894.2 |  744.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    15.62 ms |  0.42 |  33 | 2130.4 |  312.4 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.93 ms |  1.53 |  33 |  584.6 | 1138.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.13 ms |  1.56 |  33 |  572.5 | 1162.6 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   752.73 ms |  1.00 | 665 |  884.5 |  752.7 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   240.02 ms |  0.32 | 665 | 2773.9 |  240.0 | 264.32 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,122.31 ms |  1.49 | 665 |  593.2 | 1122.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,152.04 ms |  1.53 | 665 |  577.9 | 1152.0 | 261.35 MB |        1.00 |
