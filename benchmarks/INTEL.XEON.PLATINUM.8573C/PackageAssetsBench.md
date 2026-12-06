```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
INTEL XEON PLATINUM 8573C 2.99GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.2 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     3.218 ms |  1.00 |  29 | 9039.7 |   64.4 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.311 ms |  1.03 |  29 | 8784.7 |   66.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.713 ms |  1.15 |  29 | 7834.0 |   74.3 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |     4.187 ms |  1.30 |  29 | 6946.5 |   83.7 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |     4.373 ms |  1.36 |  29 | 6650.7 |   87.5 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.438 ms |  1.00 |  29 | 6554.3 |   88.8 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     5.360 ms |  1.21 |  29 | 5426.3 |  107.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |     6.925 ms |  1.56 |  29 | 4199.9 |  138.5 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |    17.495 ms |  3.94 |  29 | 1662.5 |  349.9 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    37.039 ms |  1.00 |  29 |  785.3 |  740.8 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    25.374 ms |  0.69 |  29 | 1146.3 |  507.5 |  14183806 B |        1.00 |
| Sylvan___    | Asset | 50000   |    52.696 ms |  1.43 |  29 |  552.0 | 1053.9 |  14296694 B |        1.01 |
| CsvHelper    | Asset | 50000   |    38.556 ms |  1.04 |  29 |  754.4 |  771.1 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   890.770 ms |  1.00 | 581 |  653.2 |  890.8 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   527.674 ms |  0.59 | 581 | 1102.7 |  527.7 | 281968120 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,112.894 ms |  1.25 | 581 |  522.8 | 1112.9 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   887.122 ms |  1.00 | 581 |  655.9 |  887.1 | 274040304 B |        1.00 |
