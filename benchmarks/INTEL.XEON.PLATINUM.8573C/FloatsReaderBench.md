```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
INTEL XEON PLATINUM 8573C 2.30GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.55 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.329 ms |  1.00 | 20 | 8726.2 |   93.1 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.880 ms |  1.67 | 20 | 5236.5 |  155.2 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.840 ms |  1.22 | 20 | 7154.9 |  113.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.419 ms |  1.00 | 20 | 5942.4 |  136.8 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  6.219 ms |  1.82 | 20 | 3267.2 |  248.8 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  4.123 ms |  1.21 | 20 | 4928.4 |  164.9 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.365 ms |  1.00 | 20 |  951.1 |  854.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  9.796 ms |  0.46 | 20 | 2074.3 |  391.8 |  57.84 KB |        9.88 |
| Sylvan___ | Floats | 25000 | 69.594 ms |  3.26 | 20 |  292.0 | 2783.8 |  18.62 KB |        3.18 |
| CsvHelper | Floats | 25000 | 35.479 ms |  1.66 | 20 |  572.7 | 1419.2 |   6.09 KB |        1.04 |
