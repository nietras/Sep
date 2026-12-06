```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.59 GB Available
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
| Sep______    | Row   | 50000   |     5.753 ms |  1.00 |  29 | 5055.8 |  115.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.758 ms |  1.00 |  29 | 5051.2 |  115.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.815 ms |  1.01 |  29 | 5001.7 |  116.3 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    20.008 ms |  3.48 |  29 | 1453.7 |  400.2 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.939 ms |  2.25 |  29 | 2247.9 |  258.8 |      2034 B |        7.06 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.409 ms |  1.00 |  29 | 3925.8 |  148.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     8.249 ms |  1.11 |  29 | 3525.8 |  165.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.646 ms |  3.19 |  29 | 1230.1 |  472.9 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    28.244 ms |  3.81 |  29 | 1029.8 |  564.9 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    35.884 ms |  1.00 |  29 |  810.6 |  717.7 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    19.335 ms |  0.54 |  29 | 1504.3 |  386.7 |  14190270 B |        1.00 |
| Sylvan___    | Asset | 50000   |    56.918 ms |  1.59 |  29 |  511.0 | 1138.4 |  14295531 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.965 ms |  1.23 |  29 |  661.6 |  879.3 |  15111560 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   798.950 ms |  1.00 | 581 |  728.3 |  799.0 | 273063232 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   402.170 ms |  0.50 | 581 | 1446.8 |  402.2 | 283527456 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,239.413 ms |  1.55 | 581 |  469.5 | 1239.4 | 273225624 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   982.879 ms |  1.23 | 581 |  592.0 |  982.9 | 274041960 B |        1.00 |
