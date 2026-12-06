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
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.507 ms |  1.00 |  29 | 5298.5 |  110.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.222 ms |  0.95 |  29 | 5587.8 |  104.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.396 ms |  0.98 |  29 | 5408.4 |  107.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.786 ms |  3.59 |  29 | 1474.9 |  395.7 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.739 ms |  2.31 |  29 | 2290.7 |  254.8 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.839 ms |  1.00 |  29 | 4266.7 |  136.8 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.858 ms |  1.15 |  29 | 3713.4 |  157.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.621 ms |  3.45 |  29 | 1235.4 |  472.4 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    27.973 ms |  4.09 |  29 | 1043.2 |  559.5 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    48.686 ms |  1.00 |  29 |  599.4 |  973.7 |  14133302 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    31.472 ms |  0.65 |  29 |  927.2 |  629.4 |  14222617 B |        1.01 |
| Sylvan___    | Asset | 50000   |    63.764 ms |  1.31 |  29 |  457.6 | 1275.3 |  14296363 B |        1.01 |
| CsvHelper    | Asset | 50000   |    52.918 ms |  1.09 |  29 |  551.4 | 1058.4 |  15112577 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   911.190 ms |  1.00 | 583 |  640.7 |  911.2 | 273069464 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   452.800 ms |  0.50 | 583 | 1289.3 |  452.8 | 283937416 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,311.615 ms |  1.44 | 583 |  445.1 | 1311.6 | 273228680 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,074.116 ms |  1.18 | 583 |  543.5 | 1074.1 | 274047272 B |        1.00 |
