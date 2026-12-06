```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.07 GB Available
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
| Sep______    | Row   | 50000   |     7.293 ms |  1.00 |  33 | 4563.5 |  145.9 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.784 ms |  0.81 |  33 | 5754.3 |  115.7 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     8.290 ms |  1.15 |  33 | 4014.7 |  165.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    23.215 ms |  3.23 |  33 | 1433.6 |  464.3 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    12.402 ms |  1.73 |  33 | 2683.6 |  248.0 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.305 ms |  1.00 |  33 | 4555.8 |  146.1 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    10.206 ms |  1.40 |  33 | 3260.9 |  204.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    26.299 ms |  3.61 |  33 | 1265.5 |  526.0 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    28.625 ms |  3.93 |  33 | 1162.7 |  572.5 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    44.938 ms |  1.00 |  33 |  740.6 |  898.8 |  14133162 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    40.240 ms |  0.90 |  33 |  827.1 |  804.8 |  14200453 B |        1.00 |
| Sylvan___    | Asset | 50000   |    70.199 ms |  1.57 |  33 |  474.1 | 1404.0 |  14296120 B |        1.01 |
| CsvHelper    | Asset | 50000   |    53.954 ms |  1.20 |  33 |  616.9 | 1079.1 |  15112303 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   870.141 ms |  1.00 | 665 |  765.2 |  870.1 | 273069368 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   682.285 ms |  0.79 | 665 |  975.8 |  682.3 | 284804096 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,424.170 ms |  1.64 | 665 |  467.5 | 1424.2 | 273228720 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,083.643 ms |  1.25 | 665 |  614.4 | 1083.6 | 274047248 B |        1.00 |
