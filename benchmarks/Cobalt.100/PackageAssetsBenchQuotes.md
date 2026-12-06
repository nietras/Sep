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
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.805 ms |  1.00 |  33 | 4276.7 |  156.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.850 ms |  1.01 |  33 | 4251.7 |  157.0 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     9.704 ms |  1.24 |  33 | 3439.7 |  194.1 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.004 ms |  2.82 |  33 | 1516.8 |  440.1 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    19.659 ms |  2.52 |  33 | 1697.8 |  393.2 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     9.453 ms |  1.00 |  33 | 3531.0 |  189.1 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    12.577 ms |  1.33 |  33 | 2653.9 |  251.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    25.826 ms |  2.73 |  33 | 1292.4 |  516.5 |      7480 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.470 ms |  4.60 |  33 |  767.8 |  869.4 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    50.808 ms |  1.00 |  33 |  656.9 | 1016.2 |  14133360 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    32.749 ms |  0.64 |  33 | 1019.2 |  655.0 |  14239451 B |        1.01 |
| Sylvan___    | Asset | 50000   |    65.669 ms |  1.29 |  33 |  508.3 | 1313.4 |  14296107 B |        1.01 |
| CsvHelper    | Asset | 50000   |    68.214 ms |  1.34 |  33 |  489.3 | 1364.3 |  15112285 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,000.864 ms |  1.00 | 667 |  667.1 | 1000.9 | 273069464 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   496.583 ms |  0.50 | 667 | 1344.6 |  496.6 | 280663144 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,357.886 ms |  1.36 | 667 |  491.7 | 1357.9 | 273228816 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,400.758 ms |  1.40 | 667 |  476.7 | 1400.8 | 274047152 B |        1.00 |
