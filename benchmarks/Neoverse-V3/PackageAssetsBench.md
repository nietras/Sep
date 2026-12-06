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
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   4.909 ms |  1.00 |  29 | 5924.9 |   98.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   4.796 ms |  0.98 |  29 | 6064.1 |   95.9 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   4.543 ms |  0.93 |  29 | 6402.5 |   90.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  14.055 ms |  2.86 |  29 | 2069.5 |  281.1 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |  10.221 ms |  2.08 |  29 | 2845.8 |  204.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   5.409 ms |  1.00 |  29 | 5377.0 |  108.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   6.073 ms |  1.12 |  29 | 4789.7 |  121.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  16.307 ms |  3.02 |  29 | 1783.7 |  326.1 |      7470 B |       25.94 |
| CsvHelper    | Cols  | 50000   |  23.220 ms |  4.29 |  29 | 1252.6 |  464.4 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  33.132 ms |  1.00 |  29 |  877.9 |  662.6 |  14132382 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  15.230 ms |  0.46 |  29 | 1909.7 |  304.6 |  14200852 B |        1.00 |
| Sylvan___    | Asset | 50000   |  45.906 ms |  1.39 |  29 |  633.6 |  918.1 |  14295541 B |        1.01 |
| CsvHelper    | Asset | 50000   |  38.973 ms |  1.18 |  29 |  746.3 |  779.5 |  15111568 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 607.872 ms |  1.00 | 581 |  957.2 |  607.9 | 273063040 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 304.787 ms |  0.50 | 581 | 1909.1 |  304.8 | 283358912 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 928.533 ms |  1.53 | 581 |  626.7 |  928.5 | 273225448 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 787.891 ms |  1.30 | 581 |  738.5 |  787.9 | 274042104 B |        1.00 |
