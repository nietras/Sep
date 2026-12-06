```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.08 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean     | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |---------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 | 11.08 ms |  1.00 | 41 | 3770.2 |  221.6 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.40 ms |  1.39 | 41 | 2712.8 |  307.9 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 18.10 ms |  1.63 | 41 | 2307.3 |  362.1 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 19.77 ms |  1.78 | 41 | 2113.1 |  395.3 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 75.15 ms |  6.78 | 41 |  555.9 | 1502.9 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 79.81 ms |  7.20 | 41 |  523.4 | 1596.2 |    1272 B |        4.42 |
