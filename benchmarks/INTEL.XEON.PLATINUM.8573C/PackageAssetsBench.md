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
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     3.889 ms |  1.00 |  29 | 7504.2 |   77.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.886 ms |  1.00 |  29 | 7509.8 |   77.7 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     4.493 ms |  1.16 |  29 | 6494.9 |   89.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |     4.739 ms |  1.22 |  29 | 6158.1 |   94.8 |      8659 B |       30.07 |
| CsvHelper    | Row   | 50000   |     5.104 ms |  1.31 |  29 | 5717.2 |  102.1 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     5.478 ms |  1.00 |  29 | 5327.1 |  109.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.133 ms |  1.30 |  29 | 4091.1 |  142.7 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |     9.109 ms |  1.66 |  29 | 3203.5 |  182.2 |      8660 B |       30.07 |
| CsvHelper    | Cols  | 50000   |    21.207 ms |  3.87 |  29 | 1376.0 |  424.1 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    44.540 ms |  1.00 |  29 |  655.2 |  890.8 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    31.300 ms |  0.71 |  29 |  932.3 |  626.0 |  14212205 B |        1.01 |
| Sylvan___    | Asset | 50000   |    51.929 ms |  1.18 |  29 |  561.9 | 1038.6 |  14296710 B |        1.01 |
| CsvHelper    | Asset | 50000   |    39.496 ms |  0.90 |  29 |  738.8 |  789.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,011.494 ms |  1.00 | 583 |  577.1 | 1011.5 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   554.740 ms |  0.55 | 583 | 1052.4 |  554.7 | 284168320 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,180.284 ms |  1.17 | 583 |  494.6 | 1180.3 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   958.792 ms |  0.95 | 583 |  608.9 |  958.8 | 274040304 B |        1.00 |
