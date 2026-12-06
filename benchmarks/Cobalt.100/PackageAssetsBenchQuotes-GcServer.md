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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.78 ms |  1.00 |  33 |  883.5 |  755.6 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    14.04 ms |  0.37 |  33 | 2377.4 |  280.8 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.85 ms |  1.51 |  33 |  587.1 | 1137.0 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.55 ms |  1.55 |  33 |  570.1 | 1170.9 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   774.87 ms |  1.00 | 667 |  861.7 |  774.9 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   265.48 ms |  0.34 | 667 | 2515.1 |  265.5 | 265.27 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,146.42 ms |  1.48 | 667 |  582.4 | 1146.4 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,170.86 ms |  1.51 | 667 |  570.3 | 1170.9 | 261.35 MB |        1.00 |
