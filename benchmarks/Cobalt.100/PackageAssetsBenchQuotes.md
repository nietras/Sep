```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 11.99 GB Available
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
| Sep______    | Row   | 50000   |     8.114 ms |  1.00 |  33 | 4113.5 |  162.3 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     8.077 ms |  1.00 |  33 | 4132.4 |  161.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |    10.014 ms |  1.23 |  33 | 3333.0 |  200.3 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.905 ms |  2.70 |  33 | 1523.7 |  438.1 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    19.652 ms |  2.42 |  33 | 1698.4 |  393.0 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     9.533 ms |  1.00 |  33 | 3501.2 |  190.7 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    12.647 ms |  1.33 |  33 | 2639.3 |  252.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    25.581 ms |  2.68 |  33 | 1304.8 |  511.6 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.381 ms |  4.55 |  33 |  769.4 |  867.6 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    52.493 ms |  1.00 |  33 |  635.8 | 1049.9 |  14133300 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    31.680 ms |  0.60 |  33 | 1053.6 |  633.6 |  14224017 B |        1.01 |
| Sylvan___    | Asset | 50000   |    65.509 ms |  1.25 |  33 |  509.5 | 1310.2 |  14296341 B |        1.01 |
| CsvHelper    | Asset | 50000   |    67.279 ms |  1.28 |  33 |  496.1 | 1345.6 |  15112330 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,008.282 ms |  1.00 | 667 |  662.2 | 1008.3 | 273071312 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   489.052 ms |  0.49 | 667 | 1365.3 |  489.1 | 280863224 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,355.688 ms |  1.34 | 667 |  492.5 | 1355.7 | 273228640 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,390.145 ms |  1.38 | 667 |  480.3 | 1390.1 | 274047432 B |        1.00 |
