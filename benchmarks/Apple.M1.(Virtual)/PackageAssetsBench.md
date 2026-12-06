```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.13 GB Available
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
| Sep______    | Row   | 50000   |     3.368 ms |  1.00 |  29 | 8637.1 |   67.4 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.468 ms |  1.03 |  29 | 8387.2 |   69.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.270 ms |  0.97 |  29 | 8893.6 |   65.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.031 ms |  6.25 |  29 | 1383.0 |  420.6 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |     8.624 ms |  2.56 |  29 | 3372.6 |  172.5 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.502 ms |  1.00 |  29 | 6461.0 |   90.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     5.108 ms |  1.14 |  29 | 5694.5 |  102.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.862 ms |  5.08 |  29 | 1272.2 |  457.2 |      7477 B |       25.96 |
| CsvHelper    | Cols  | 50000   |    19.478 ms |  4.33 |  29 | 1493.2 |  389.6 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    41.567 ms |  1.00 |  29 |  699.7 |  831.3 |  14133320 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    38.004 ms |  0.92 |  29 |  765.3 |  760.1 |  14205551 B |        1.01 |
| Sylvan___    | Asset | 50000   |    66.245 ms |  1.60 |  29 |  439.1 | 1324.9 |  14296266 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.178 ms |  1.04 |  29 |  673.6 |  863.6 |  15112629 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   778.655 ms |  1.00 | 581 |  747.3 |  778.7 | 273069368 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   597.859 ms |  0.77 | 581 |  973.3 |  597.9 | 284101344 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,301.830 ms |  1.68 | 581 |  447.0 | 1301.8 | 273228680 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   830.412 ms |  1.07 | 581 |  700.7 |  830.4 | 274047280 B |        1.00 |
