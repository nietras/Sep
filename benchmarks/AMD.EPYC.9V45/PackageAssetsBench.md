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
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   1.985 ms |  1.00 |  29 | 14649.3 |   39.7 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.119 ms |  1.07 |  29 | 13725.6 |   42.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   2.433 ms |  1.23 |  29 | 11956.0 |   48.7 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.026 ms |  1.53 |  29 |  9612.7 |   60.5 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   3.033 ms |  1.53 |  29 |  9591.4 |   60.7 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   2.812 ms |  1.00 |  29 | 10343.5 |   56.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   4.026 ms |  1.43 |  29 |  7224.7 |   80.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   4.676 ms |  1.66 |  29 |  6219.6 |   93.5 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  13.112 ms |  4.66 |  29 |  2218.3 |  262.2 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  31.380 ms |  1.00 |  29 |   926.9 |  627.6 |  14132914 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  18.372 ms |  0.59 |  29 |  1583.1 |  367.4 |  14221870 B |        1.01 |
| Sylvan___    | Asset | 50000   |  34.927 ms |  1.11 |  29 |   832.8 |  698.5 |  14297251 B |        1.01 |
| CsvHelper    | Asset | 50000   |  30.390 ms |  0.97 |  29 |   957.1 |  607.8 |  15112540 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 558.010 ms |  1.00 | 581 |  1042.8 |  558.0 | 273067392 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 362.623 ms |  0.65 | 581 |  1604.6 |  362.6 | 285115688 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 696.792 ms |  1.25 | 581 |   835.1 |  696.8 | 273228728 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 599.730 ms |  1.07 | 581 |   970.2 |  599.7 | 274048040 B |        1.00 |
