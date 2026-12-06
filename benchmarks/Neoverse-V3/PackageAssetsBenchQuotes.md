```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-V3, 4 physical cores
Memory: 15.57 GB Total, 11.61 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     6.109 ms |  1.00 |  33 | 5448.5 |  122.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     6.324 ms |  1.04 |  33 | 5263.1 |  126.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     8.622 ms |  1.41 |  33 | 3860.2 |  172.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    16.490 ms |  2.70 |  33 | 2018.3 |  329.8 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    16.552 ms |  2.71 |  33 | 2010.8 |  331.0 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.615 ms |  1.00 |  33 | 4370.8 |  152.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    11.007 ms |  1.45 |  33 | 3023.8 |  220.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    20.412 ms |  2.68 |  33 | 1630.5 |  408.2 |      7470 B |       25.94 |
| CsvHelper    | Cols  | 50000   |    34.989 ms |  4.60 |  33 |  951.2 |  699.8 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    32.054 ms |  1.00 |  33 | 1038.3 |  641.1 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    19.355 ms |  0.60 |  33 | 1719.6 |  387.1 |  14184618 B |        1.00 |
| Sylvan___    | Asset | 50000   |    50.161 ms |  1.56 |  33 |  663.5 | 1003.2 |  14295524 B |        1.01 |
| CsvHelper    | Asset | 50000   |    48.046 ms |  1.50 |  33 |  692.7 |  960.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   707.167 ms |  1.00 | 665 |  941.5 |  707.2 | 273063080 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   355.228 ms |  0.50 | 665 | 1874.3 |  355.2 | 281579400 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,004.619 ms |  1.42 | 665 |  662.7 | 1004.6 | 273225440 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,021.006 ms |  1.44 | 665 |  652.1 | 1021.0 | 274042184 B |        1.00 |
