```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   2.626 ms |  1.00 |  29 | 11078.2 |   52.5 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.677 ms |  1.02 |  29 | 10866.0 |   53.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.043 ms |  1.16 |  29 |  9557.2 |   60.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.214 ms |  1.22 |  29 |  9050.9 |   64.3 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   3.312 ms |  1.26 |  29 |  8782.5 |   66.2 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   3.554 ms |  1.00 |  29 |  8183.5 |   71.1 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   4.908 ms |  1.38 |  29 |  5925.9 |   98.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   5.553 ms |  1.56 |  29 |  5237.6 |  111.1 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  13.925 ms |  3.92 |  29 |  2088.7 |  278.5 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  35.693 ms |  1.00 |  29 |   814.9 |  713.9 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  21.682 ms |  0.61 |  29 |  1341.5 |  433.6 |  14197662 B |        1.00 |
| Sylvan___    | Asset | 50000   |  38.290 ms |  1.08 |  29 |   759.6 |  765.8 |  14296710 B |        1.01 |
| CsvHelper    | Asset | 50000   |  31.875 ms |  0.90 |  29 |   912.5 |  637.5 |  15111568 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 744.442 ms |  1.00 | 581 |   781.6 |  744.4 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 444.091 ms |  0.60 | 581 |  1310.3 |  444.1 | 281994384 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 872.458 ms |  1.18 | 581 |   666.9 |  872.5 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 685.048 ms |  0.92 | 581 |   849.4 |  685.0 | 274040304 B |        1.00 |
