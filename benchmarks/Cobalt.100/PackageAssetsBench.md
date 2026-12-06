```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.02 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.392 ms |  1.00 |  29 | 5412.3 |  107.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.376 ms |  1.00 |  29 | 5428.3 |  107.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.274 ms |  0.98 |  29 | 5532.9 |  105.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.812 ms |  3.68 |  29 | 1472.9 |  396.2 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.738 ms |  2.36 |  29 | 2290.9 |  254.8 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.560 ms |  1.00 |  29 | 4448.1 |  131.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.533 ms |  1.15 |  29 | 3873.7 |  150.7 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.355 ms |  3.56 |  29 | 1249.5 |  467.1 |      7477 B |       25.96 |
| CsvHelper    | Cols  | 50000   |    27.982 ms |  4.27 |  29 | 1042.8 |  559.6 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    48.563 ms |  1.00 |  29 |  600.9 |  971.3 |  14134146 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    30.675 ms |  0.63 |  29 |  951.3 |  613.5 |  14228546 B |        1.01 |
| Sylvan___    | Asset | 50000   |    64.322 ms |  1.33 |  29 |  453.7 | 1286.4 |  14296200 B |        1.01 |
| CsvHelper    | Asset | 50000   |    51.946 ms |  1.07 |  29 |  561.8 | 1038.9 |  15112567 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   898.151 ms |  1.00 | 583 |  650.0 |  898.2 | 273069368 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   445.859 ms |  0.50 | 583 | 1309.3 |  445.9 | 282658112 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,313.035 ms |  1.46 | 583 |  444.6 | 1313.0 | 273228912 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,065.094 ms |  1.19 | 583 |  548.1 | 1065.1 | 274047376 B |        1.00 |
