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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.92 ms |  1.00 |  33 |  880.3 |  758.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    14.12 ms |  0.37 |  33 | 2364.5 |  282.3 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.73 ms |  1.50 |  33 |  588.4 | 1134.5 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.80 ms |  1.55 |  33 |  567.7 | 1176.0 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   775.84 ms |  1.00 | 667 |  860.6 |  775.8 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   249.95 ms |  0.32 | 667 | 2671.4 |  249.9 |  265.4 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,157.85 ms |  1.49 | 667 |  576.7 | 1157.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,172.55 ms |  1.51 | 667 |  569.4 | 1172.5 | 261.35 MB |        1.00 |
