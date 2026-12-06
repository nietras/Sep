```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.26GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.28 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   3.542 ms |  1.00 |  33 | 9396.6 |   70.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   3.631 ms |  1.03 |  33 | 9165.0 |   72.6 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   4.031 ms |  1.14 |  33 | 8257.0 |   80.6 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  14.086 ms |  3.98 |  33 | 2362.7 |  281.7 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |   4.344 ms |  1.23 |  33 | 7661.9 |   86.9 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   4.282 ms |  1.00 |  33 | 7772.5 |   85.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.746 ms |  1.34 |  33 | 5792.3 |  114.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  16.982 ms |  3.97 |  33 | 1959.9 |  339.6 |      8662 B |       30.08 |
| CsvHelper    | Cols  | 50000   |  15.935 ms |  3.72 |  33 | 2088.6 |  318.7 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  31.831 ms |  1.00 |  33 | 1045.6 |  636.6 |  14132908 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  19.570 ms |  0.62 |  33 | 1700.6 |  391.4 |  14222202 B |        1.01 |
| Sylvan___    | Asset | 50000   |  45.724 ms |  1.44 |  33 |  727.9 |  914.5 |  14297097 B |        1.01 |
| CsvHelper    | Asset | 50000   |  33.986 ms |  1.07 |  33 |  979.3 |  679.7 |  15112718 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 620.509 ms |  1.00 | 665 | 1073.0 |  620.5 | 273067192 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 399.421 ms |  0.64 | 665 | 1666.9 |  399.4 | 282635568 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 916.133 ms |  1.48 | 665 |  726.7 |  916.1 | 273228680 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 669.510 ms |  1.08 | 665 |  994.5 |  669.5 | 274045760 B |        1.00 |
