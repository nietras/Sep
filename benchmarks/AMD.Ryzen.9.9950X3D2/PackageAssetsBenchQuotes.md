```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 54.23 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   2.228 ms |  1.00 |  33 | 14977.9 |   44.6 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.253 ms |  1.01 |  33 | 14816.7 |   45.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   2.660 ms |  1.19 |  33 | 12549.0 |   53.2 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  10.671 ms |  4.79 |  33 |  3127.7 |  213.4 |      8660 B |       30.07 |
| CsvHelper    | Row   | 50000   |   2.822 ms |  1.27 |  33 | 11827.8 |   56.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   2.770 ms |  1.00 |  33 | 12050.2 |   55.4 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   3.897 ms |  1.41 |  33 |  8564.0 |   77.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  12.538 ms |  4.53 |  33 |  2662.1 |  250.8 |      8662 B |       30.08 |
| CsvHelper    | Cols  | 50000   |  12.758 ms |  4.61 |  33 |  2616.1 |  255.2 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  21.489 ms |  1.00 |  33 |  1553.2 |  429.8 |  14132389 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  10.212 ms |  0.48 |  33 |  3268.5 |  204.2 |  14302910 B |        1.01 |
| Sylvan___    | Asset | 50000   |  33.161 ms |  1.54 |  33 |  1006.5 |  663.2 |  14296726 B |        1.01 |
| CsvHelper    | Asset | 50000   |  25.804 ms |  1.20 |  33 |  1293.5 |  516.1 |  15111672 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 436.083 ms |  1.00 | 667 |  1531.1 |  436.1 | 273063040 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 204.385 ms |  0.47 | 667 |  3266.9 |  204.4 | 275968428 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 657.610 ms |  1.51 | 667 |  1015.4 |  657.6 | 273226808 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 511.984 ms |  1.18 | 667 |  1304.2 |  512.0 | 274042120 B |        1.00 |
