```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 11.99 GB Available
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
| Sep______ | Asset | 50000   |    32.95 ms |  1.00 |  29 |  885.7 |  659.0 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.02 ms |  0.37 |  29 | 2427.2 |  240.5 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.17 ms |  1.65 |  29 |  538.7 | 1083.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    42.34 ms |  1.29 |  29 |  689.2 |  846.8 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   673.04 ms |  1.00 | 583 |  867.4 |  673.0 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   202.20 ms |  0.30 | 583 | 2887.1 |  202.2 | 269.33 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,083.16 ms |  1.61 | 583 |  539.0 | 1083.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   851.85 ms |  1.27 | 583 |  685.3 |  851.8 | 261.35 MB |        1.00 |
