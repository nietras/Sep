```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.08 GB Available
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
| Sep______ | Asset | 50000   |    33.08 ms |  1.00 |  29 |  882.2 |  661.6 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    11.15 ms |  0.34 |  29 | 2617.3 |  223.0 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.54 ms |  1.65 |  29 |  535.0 | 1090.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    42.57 ms |  1.29 |  29 |  685.5 |  851.4 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   683.36 ms |  1.00 | 583 |  854.3 |  683.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   228.00 ms |  0.33 | 583 | 2560.4 |  228.0 | 267.84 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,103.17 ms |  1.61 | 583 |  529.2 | 1103.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   862.59 ms |  1.26 | 583 |  676.8 |  862.6 | 261.35 MB |        1.00 |
