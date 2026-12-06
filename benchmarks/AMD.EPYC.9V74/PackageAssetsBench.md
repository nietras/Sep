```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   3.102 ms |  1.00 |  29 | 9406.9 |   62.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   3.322 ms |  1.07 |  29 | 8785.0 |   66.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.325 ms |  1.07 |  29 | 8775.5 |   66.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   4.171 ms |  1.34 |  29 | 6995.6 |   83.4 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   4.557 ms |  1.47 |  29 | 6404.3 |   91.1 |      1264 B |        4.39 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   4.348 ms |  1.00 |  29 | 6710.8 |   87.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.632 ms |  1.30 |  29 | 5181.6 |  112.6 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   6.728 ms |  1.55 |  29 | 4337.6 |  134.6 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  18.563 ms |  4.27 |  29 | 1572.0 |  371.3 |   1262624 B |    4,384.11 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  38.840 ms |  1.00 |  29 |  751.3 |  776.8 |  14133151 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  25.583 ms |  0.66 |  29 | 1140.7 |  511.7 |  14199698 B |        1.00 |
| Sylvan___    | Asset | 50000   |  43.251 ms |  1.11 |  29 |  674.7 |  865.0 |  14297251 B |        1.01 |
| CsvHelper    | Asset | 50000   |  39.767 ms |  1.02 |  29 |  733.8 |  795.3 |  15113355 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 796.830 ms |  1.00 | 583 |  732.6 |  796.8 | 273067408 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 520.142 ms |  0.65 | 583 | 1122.4 |  520.1 | 284477448 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 923.297 ms |  1.16 | 583 |  632.3 |  923.3 | 273228664 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 861.411 ms |  1.08 | 583 |  677.7 |  861.4 | 274045656 B |        1.00 |
