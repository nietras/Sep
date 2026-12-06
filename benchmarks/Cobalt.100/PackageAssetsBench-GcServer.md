```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.02 GB Available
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
| Sep______ | Asset | 50000   |    33.13 ms |  1.00 |  29 |  880.7 |  662.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    11.36 ms |  0.34 |  29 | 2569.4 |  227.1 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.29 ms |  1.64 |  29 |  537.5 | 1085.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    42.83 ms |  1.29 |  29 |  681.3 |  856.7 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   683.24 ms |  1.00 | 583 |  854.4 |  683.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   202.05 ms |  0.30 | 583 | 2889.3 |  202.0 | 268.02 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,098.33 ms |  1.61 | 583 |  531.5 | 1098.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   854.49 ms |  1.25 | 583 |  683.2 |  854.5 | 261.35 MB |        1.00 |
