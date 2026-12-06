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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  3.445 ms |  1.00 | 20 | 5898.6 |  137.8 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.123 ms |  6.71 | 20 |  878.8 |  924.9 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.203 ms |  2.38 | 20 | 2477.2 |  328.1 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.698 ms |  1.00 | 20 | 4325.3 |  187.9 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.104 ms |  5.56 | 20 |  778.4 | 1044.2 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.697 ms |  2.07 | 20 | 2095.5 |  387.9 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 20.903 ms |  1.00 | 20 |  972.1 |  836.1 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.572 ms |  0.31 | 20 | 3091.7 |  262.9 |  53.15 KB |        9.08 |
| Sylvan___ | Floats | 25000 | 89.025 ms |  4.26 | 20 |  228.2 | 3561.0 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.766 ms |  1.85 | 20 |  524.2 | 1550.6 |   6.09 KB |        1.04 |
