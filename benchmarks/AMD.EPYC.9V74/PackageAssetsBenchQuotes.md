```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.29 GB Available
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
| Sep______    | Row   | 50000   |     6.013 ms |  1.00 |  33 | 5535.0 |  120.3 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     6.061 ms |  1.01 |  33 | 5490.9 |  121.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     6.486 ms |  1.08 |  33 | 5131.1 |  129.7 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.599 ms |  3.26 |  33 | 1698.2 |  392.0 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |     6.405 ms |  1.07 |  33 | 5196.2 |  128.1 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.109 ms |  1.00 |  33 | 4681.7 |  142.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     8.988 ms |  1.26 |  33 | 3702.8 |  179.8 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.761 ms |  3.20 |  33 | 1462.3 |  455.2 |      8669 B |       30.10 |
| CsvHelper    | Cols  | 50000   |    21.193 ms |  2.98 |  33 | 1570.4 |  423.9 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    42.116 ms |  1.00 |  33 |  790.2 |  842.3 |  14132783 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    26.963 ms |  0.64 |  33 | 1234.4 |  539.3 |  14195894 B |        1.00 |
| Sylvan___    | Asset | 50000   |    62.402 ms |  1.48 |  33 |  533.4 | 1248.0 |  14297033 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.476 ms |  1.03 |  33 |  765.5 |  869.5 |  15112847 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   819.376 ms |  1.00 | 665 |  812.6 |  819.4 | 273067384 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   506.234 ms |  0.62 | 665 | 1315.2 |  506.2 | 279837136 B |        1.02 |
| Sylvan___    | Asset | 1000000 | 1,194.149 ms |  1.46 | 665 |  557.6 | 1194.1 | 273228840 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   860.810 ms |  1.05 | 665 |  773.5 |  860.8 | 274045480 B |        1.00 |
