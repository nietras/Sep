```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6973P-C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.15 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   2.737 ms |  1.00 |  29 | 10626.6 |   54.7 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.823 ms |  1.03 |  29 | 10301.5 |   56.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.091 ms |  1.13 |  29 |  9410.7 |   61.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.590 ms |  1.31 |  29 |  8102.9 |   71.8 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   3.788 ms |  1.38 |  29 |  7678.2 |   75.8 |      1264 B |        4.39 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   4.340 ms |  1.00 |  29 |  6701.6 |   86.8 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.224 ms |  1.20 |  29 |  5567.8 |  104.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   6.061 ms |  1.40 |  29 |  4798.7 |  121.2 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  15.432 ms |  3.56 |  29 |  1884.8 |  308.6 |   1262624 B |    4,384.11 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  32.247 ms |  1.00 |  29 |   902.0 |  644.9 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  26.472 ms |  0.82 |  29 |  1098.7 |  529.4 |  14191157 B |        1.00 |
| Sylvan___    | Asset | 50000   |  44.834 ms |  1.40 |  29 |   648.8 |  896.7 |  14296716 B |        1.01 |
| CsvHelper    | Asset | 50000   |  35.472 ms |  1.10 |  29 |   820.0 |  709.4 |  15111560 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 814.355 ms |  1.00 | 581 |   714.5 |  814.4 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 491.643 ms |  0.61 | 581 |  1183.5 |  491.6 | 281979632 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 950.634 ms |  1.17 | 581 |   612.1 |  950.6 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 806.613 ms |  1.00 | 581 |   721.4 |  806.6 | 274040296 B |        1.00 |
