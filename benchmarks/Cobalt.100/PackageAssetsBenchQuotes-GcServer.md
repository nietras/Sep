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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    38.18 ms |  1.00 |  33 |  874.3 |  763.5 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    13.48 ms |  0.35 |  33 | 2476.2 |  269.6 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.91 ms |  1.49 |  33 |  586.5 | 1138.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.29 ms |  1.53 |  33 |  572.6 | 1165.9 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   773.83 ms |  1.00 | 667 |  862.9 |  773.8 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   271.78 ms |  0.35 | 667 | 2456.8 |  271.8 | 262.93 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 1,152.21 ms |  1.49 | 667 |  579.5 | 1152.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,173.02 ms |  1.52 | 667 |  569.2 | 1173.0 | 261.35 MB |        1.00 |
