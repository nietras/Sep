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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.251 ms |  1.00 |  33 | 4589.8 |  145.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.395 ms |  1.02 |  33 | 4500.8 |  147.9 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     9.099 ms |  1.26 |  33 | 3657.9 |  182.0 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.214 ms |  2.93 |  33 | 1568.9 |  424.3 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    18.592 ms |  2.57 |  33 | 1790.1 |  371.8 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     8.316 ms |  1.00 |  33 | 4002.0 |  166.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    11.499 ms |  1.38 |  33 | 2894.4 |  230.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    25.549 ms |  3.07 |  33 | 1302.7 |  511.0 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.157 ms |  5.19 |  33 |  771.2 |  863.1 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    39.321 ms |  1.00 |  33 |  846.4 |  786.4 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    21.349 ms |  0.54 |  33 | 1559.0 |  427.0 |  14189866 B |        1.00 |
| Sylvan___    | Asset | 50000   |    58.446 ms |  1.49 |  33 |  569.4 | 1168.9 |  14295507 B |        1.01 |
| CsvHelper    | Asset | 50000   |    60.212 ms |  1.53 |  33 |  552.7 | 1204.2 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   882.616 ms |  1.00 | 665 |  754.3 |  882.6 | 273063016 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   380.689 ms |  0.43 | 665 | 1748.9 |  380.7 | 276429232 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 1,271.178 ms |  1.44 | 665 |  523.8 | 1271.2 | 273225536 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,283.297 ms |  1.45 | 665 |  518.8 | 1283.3 | 274042032 B |        1.00 |
