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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.269 ms |  1.00 |  33 | 4592.0 |  145.4 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.866 ms |  1.08 |  33 | 4243.3 |  157.3 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     9.468 ms |  1.30 |  33 | 3525.4 |  189.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.917 ms |  3.02 |  33 | 1522.9 |  438.3 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    19.681 ms |  2.71 |  33 | 1695.9 |  393.6 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     9.251 ms |  1.00 |  33 | 3607.9 |  185.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    12.294 ms |  1.33 |  33 | 2714.9 |  245.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    26.018 ms |  2.81 |  33 | 1282.9 |  520.4 |      7480 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.548 ms |  4.71 |  33 |  766.4 |  871.0 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    50.571 ms |  1.00 |  33 |  660.0 | 1011.4 |  14133151 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    30.912 ms |  0.61 |  33 | 1079.7 |  618.2 |  14226393 B |        1.01 |
| Sylvan___    | Asset | 50000   |    66.225 ms |  1.31 |  33 |  504.0 | 1324.5 |  14296160 B |        1.01 |
| CsvHelper    | Asset | 50000   |    66.799 ms |  1.32 |  33 |  499.7 | 1336.0 |  15112440 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   993.338 ms |  1.00 | 667 |  672.2 |  993.3 | 273069496 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   473.945 ms |  0.48 | 667 | 1408.8 |  473.9 | 281087472 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,352.791 ms |  1.36 | 667 |  493.6 | 1352.8 | 273228632 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,390.613 ms |  1.40 | 667 |  480.2 | 1390.6 | 274047416 B |        1.00 |
