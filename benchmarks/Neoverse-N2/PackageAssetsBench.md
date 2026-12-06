```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.62 GB Available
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
| Sep______    | Row   | 50000   |     5.332 ms |  1.00 |  29 | 5454.8 |  106.6 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.538 ms |  1.04 |  29 | 5252.2 |  110.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.485 ms |  1.03 |  29 | 5302.5 |  109.7 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.775 ms |  3.71 |  29 | 1470.8 |  395.5 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.725 ms |  2.39 |  29 | 2285.7 |  254.5 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.973 ms |  1.00 |  29 | 4171.0 |  139.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.812 ms |  1.12 |  29 | 3723.1 |  156.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.448 ms |  3.36 |  29 | 1240.4 |  469.0 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    27.887 ms |  4.00 |  29 | 1043.0 |  557.7 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    35.034 ms |  1.00 |  29 |  830.2 |  700.7 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    18.954 ms |  0.54 |  29 | 1534.5 |  379.1 |  14191654 B |        1.00 |
| Sylvan___    | Asset | 50000   |    57.058 ms |  1.63 |  29 |  509.8 | 1141.2 |  14295531 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.245 ms |  1.23 |  29 |  672.6 |  864.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   787.253 ms |  1.00 | 581 |  739.1 |  787.3 | 273063112 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   381.896 ms |  0.49 | 581 | 1523.7 |  381.9 | 282522704 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,229.113 ms |  1.56 | 581 |  473.4 | 1229.1 | 273225624 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   964.597 ms |  1.23 | 581 |  603.2 |  964.6 | 274042080 B |        1.00 |
