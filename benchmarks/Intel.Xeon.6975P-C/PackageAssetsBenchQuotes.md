```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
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
| Sep______    | Row   | 50000   |     4.405 ms |  1.00 |  33 | 7555.5 |   88.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     4.449 ms |  1.01 |  33 | 7480.0 |   89.0 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     4.672 ms |  1.06 |  33 | 7123.0 |   93.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    18.668 ms |  4.24 |  33 | 1782.8 |  373.4 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |     4.913 ms |  1.12 |  33 | 6774.6 |   98.3 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     5.398 ms |  1.00 |  33 | 6166.0 |  108.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.160 ms |  1.33 |  33 | 4648.3 |  143.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    21.094 ms |  3.91 |  33 | 1577.8 |  421.9 |      8669 B |       30.10 |
| CsvHelper    | Cols  | 50000   |    18.340 ms |  3.40 |  33 | 1814.7 |  366.8 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    33.638 ms |  1.00 |  33 |  989.4 |  672.8 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    23.090 ms |  0.69 |  33 | 1441.4 |  461.8 |  14199580 B |        1.00 |
| Sylvan___    | Asset | 50000   |    53.754 ms |  1.60 |  33 |  619.2 | 1075.1 |  14296716 B |        1.01 |
| CsvHelper    | Asset | 50000   |    32.292 ms |  0.96 |  33 | 1030.7 |  645.8 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   760.039 ms |  1.00 | 665 |  876.0 |  760.0 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   474.959 ms |  0.63 | 665 | 1401.8 |  475.0 | 279752472 B |        1.02 |
| Sylvan___    | Asset | 1000000 | 1,198.170 ms |  1.58 | 665 |  555.7 | 1198.2 | 273225728 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   764.654 ms |  1.01 | 665 |  870.7 |  764.7 | 274040304 B |        1.00 |
