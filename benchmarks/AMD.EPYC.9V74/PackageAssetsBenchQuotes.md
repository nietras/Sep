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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.774 ms |  1.00 |  33 | 5780.2 |  115.5 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.898 ms |  1.02 |  33 | 5659.5 |  118.0 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     6.147 ms |  1.06 |  33 | 5429.5 |  122.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.967 ms |  3.46 |  33 | 1671.6 |  399.3 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |     6.114 ms |  1.06 |  33 | 5459.3 |  122.3 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.999 ms |  1.00 |  33 | 4768.7 |  140.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     8.754 ms |  1.25 |  33 | 3813.0 |  175.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.180 ms |  3.17 |  33 | 1504.8 |  443.6 |      8669 B |       30.10 |
| CsvHelper    | Cols  | 50000   |    22.707 ms |  3.24 |  33 | 1469.9 |  454.1 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    41.163 ms |  1.00 |  33 |  810.9 |  823.3 |  14132804 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    27.984 ms |  0.68 |  33 | 1192.7 |  559.7 |  14183681 B |        1.00 |
| Sylvan___    | Asset | 50000   |    57.254 ms |  1.39 |  33 |  583.0 | 1145.1 |  14297115 B |        1.01 |
| CsvHelper    | Asset | 50000   |    46.721 ms |  1.14 |  33 |  714.4 |  934.4 |  15112595 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   890.674 ms |  1.00 | 667 |  749.7 |  890.7 | 273067208 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   540.124 ms |  0.61 | 667 | 1236.2 |  540.1 | 283815000 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,203.806 ms |  1.35 | 667 |  554.7 | 1203.8 | 273228768 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   952.278 ms |  1.07 | 667 |  701.2 |  952.3 | 274047488 B |        1.00 |
