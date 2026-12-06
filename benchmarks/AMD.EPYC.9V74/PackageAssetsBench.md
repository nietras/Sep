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
| Sep______    | Row   | 50000   |   3.017 ms |  1.00 |  29 | 9671.0 |   60.3 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   3.119 ms |  1.03 |  29 | 9356.3 |   62.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.255 ms |  1.08 |  29 | 8964.2 |   65.1 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   4.032 ms |  1.34 |  29 | 7237.2 |   80.6 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   4.335 ms |  1.44 |  29 | 6731.9 |   86.7 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   4.154 ms |  1.00 |  29 | 7024.8 |   83.1 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.187 ms |  1.25 |  29 | 5625.9 |  103.7 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   6.689 ms |  1.61 |  29 | 4362.5 |  133.8 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  18.307 ms |  4.41 |  29 | 1594.0 |  366.1 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  39.543 ms |  1.00 |  29 |  738.0 |  790.9 |  14132950 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  24.957 ms |  0.63 |  29 | 1169.2 |  499.1 |  14199262 B |        1.00 |
| Sylvan___    | Asset | 50000   |  44.780 ms |  1.13 |  29 |  651.7 |  895.6 |  14297097 B |        1.01 |
| CsvHelper    | Asset | 50000   |  43.413 ms |  1.10 |  29 |  672.2 |  868.3 |  15112011 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 833.065 ms |  1.00 | 583 |  700.8 |  833.1 | 273067480 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 496.155 ms |  0.60 | 583 | 1176.6 |  496.2 | 282991968 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 919.985 ms |  1.11 | 583 |  634.6 |  920.0 | 273228920 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 847.981 ms |  1.02 | 583 |  688.4 |  848.0 | 274045824 B |        1.00 |
