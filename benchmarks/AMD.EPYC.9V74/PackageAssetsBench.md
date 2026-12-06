```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.26 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   3.239 ms |  1.00 |  29 | 8980.1 |   64.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   3.160 ms |  0.98 |  29 | 9205.2 |   63.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.290 ms |  1.02 |  29 | 8841.2 |   65.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.881 ms |  1.20 |  29 | 7494.4 |   77.6 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   4.320 ms |  1.33 |  29 | 6733.4 |   86.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   4.209 ms |  1.00 |  29 | 6909.9 |   84.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.194 ms |  1.23 |  29 | 5600.0 |  103.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   6.686 ms |  1.59 |  29 | 4350.2 |  133.7 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  17.255 ms |  4.10 |  29 | 1685.6 |  345.1 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  40.563 ms |  1.00 |  29 |  717.1 |  811.3 |  14132951 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  25.001 ms |  0.62 |  29 | 1163.4 |  500.0 |  14187707 B |        1.00 |
| Sylvan___    | Asset | 50000   |  43.753 ms |  1.08 |  29 |  664.8 |  875.1 |  14297101 B |        1.01 |
| CsvHelper    | Asset | 50000   |  39.531 ms |  0.97 |  29 |  735.8 |  790.6 |  15112201 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 754.078 ms |  1.00 | 581 |  771.6 |  754.1 | 273067312 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 462.352 ms |  0.61 | 581 | 1258.5 |  462.4 | 282667896 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 906.881 ms |  1.20 | 581 |  641.6 |  906.9 | 273228832 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 786.500 ms |  1.04 | 581 |  739.8 |  786.5 | 274046320 B |        1.00 |
