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
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.208 ms |  1.00 |  29 | 5602.6 |  104.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.355 ms |  1.03 |  29 | 5449.4 |  107.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.194 ms |  1.00 |  29 | 5618.8 |  103.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.716 ms |  3.79 |  29 | 1480.1 |  394.3 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.560 ms |  2.41 |  29 | 2323.3 |  251.2 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.729 ms |  1.00 |  29 | 4336.4 |  134.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.632 ms |  1.13 |  29 | 3823.4 |  152.6 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.389 ms |  3.48 |  29 | 1247.6 |  467.8 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    28.080 ms |  4.17 |  29 | 1039.2 |  561.6 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    48.977 ms |  1.00 |  29 |  595.8 |  979.5 |  14133282 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    30.863 ms |  0.63 |  29 |  945.5 |  617.3 |  14226548 B |        1.01 |
| Sylvan___    | Asset | 50000   |    63.529 ms |  1.30 |  29 |  459.3 | 1270.6 |  14296444 B |        1.01 |
| CsvHelper    | Asset | 50000   |    52.187 ms |  1.07 |  29 |  559.2 | 1043.7 |  15112298 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   900.780 ms |  1.00 | 583 |  648.1 |  900.8 | 273069328 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   446.434 ms |  0.50 | 583 | 1307.7 |  446.4 | 282193216 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,305.126 ms |  1.45 | 583 |  447.3 | 1305.1 | 273228792 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,083.920 ms |  1.20 | 583 |  538.6 | 1083.9 | 274047280 B |        1.00 |
