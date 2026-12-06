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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     8.308 ms |  1.00 |  33 | 4006.0 |  166.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     8.453 ms |  1.02 |  33 | 3937.2 |  169.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |    10.223 ms |  1.23 |  33 | 3255.6 |  204.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.068 ms |  2.66 |  33 | 1508.2 |  441.4 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    19.826 ms |  2.39 |  33 | 1678.7 |  396.5 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     9.629 ms |  1.00 |  33 | 3456.6 |  192.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    12.963 ms |  1.35 |  33 | 2567.5 |  259.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    26.013 ms |  2.70 |  33 | 1279.4 |  520.3 |      7480 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.754 ms |  4.54 |  33 |  760.7 |  875.1 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    40.093 ms |  1.00 |  33 |  830.1 |  801.9 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    22.213 ms |  0.55 |  33 | 1498.3 |  444.3 |  14186855 B |        1.00 |
| Sylvan___    | Asset | 50000   |    58.924 ms |  1.47 |  33 |  564.8 | 1178.5 |  14295507 B |        1.01 |
| CsvHelper    | Asset | 50000   |    59.731 ms |  1.49 |  33 |  557.2 | 1194.6 |  15111560 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   892.465 ms |  1.00 | 665 |  746.0 |  892.5 | 273063064 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   383.402 ms |  0.43 | 665 | 1736.6 |  383.4 | 280006992 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,279.136 ms |  1.43 | 665 |  520.5 | 1279.1 | 273225552 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,310.158 ms |  1.47 | 665 |  508.2 | 1310.2 | 274041952 B |        1.00 |
