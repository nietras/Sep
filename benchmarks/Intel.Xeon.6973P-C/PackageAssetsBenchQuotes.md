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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     4.779 ms |  1.00 |  33 | 6964.2 |   95.6 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     4.853 ms |  1.02 |  33 | 6858.4 |   97.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.046 ms |  1.06 |  33 | 6595.8 |  100.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.047 ms |  4.40 |  33 | 1581.3 |  420.9 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |     5.581 ms |  1.17 |  33 | 5963.8 |  111.6 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.476 ms |  1.00 |  33 | 5138.9 |  129.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.659 ms |  1.18 |  33 | 4345.3 |  153.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    24.121 ms |  3.72 |  33 | 1379.8 |  482.4 |      8671 B |       30.11 |
| CsvHelper    | Cols  | 50000   |    20.628 ms |  3.19 |  33 | 1613.4 |  412.6 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    34.949 ms |  1.00 |  33 |  952.3 |  699.0 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    23.474 ms |  0.67 |  33 | 1417.8 |  469.5 |  14202950 B |        1.01 |
| Sylvan___    | Asset | 50000   |    60.464 ms |  1.73 |  33 |  550.4 | 1209.3 |  14296694 B |        1.01 |
| CsvHelper    | Asset | 50000   |    37.408 ms |  1.07 |  33 |  889.7 |  748.2 |  15111560 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   870.222 ms |  1.00 | 665 |  765.1 |  870.2 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   528.653 ms |  0.61 | 665 | 1259.4 |  528.7 | 280907080 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,340.256 ms |  1.55 | 665 |  496.8 | 1340.3 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   904.957 ms |  1.04 | 665 |  735.7 |  905.0 | 274040296 B |        1.00 |
