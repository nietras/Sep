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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.627 ms |  1.00 |  33 | 5914.6 |  112.5 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.629 ms |  1.00 |  33 | 5912.6 |  112.6 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.843 ms |  1.04 |  33 | 5695.9 |  116.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.897 ms |  4.07 |  33 | 1453.6 |  457.9 |      8671 B |       30.11 |
| CsvHelper    | Row   | 50000   |     6.344 ms |  1.13 |  33 | 5246.1 |  126.9 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.773 ms |  1.00 |  33 | 4914.2 |  135.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     8.399 ms |  1.24 |  33 | 3962.5 |  168.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    25.034 ms |  3.70 |  33 | 1329.4 |  500.7 |      8672 B |       30.11 |
| CsvHelper    | Cols  | 50000   |    21.706 ms |  3.20 |  33 | 1533.3 |  434.1 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    44.679 ms |  1.00 |  33 |  744.9 |  893.6 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    26.915 ms |  0.60 |  33 | 1236.6 |  538.3 |  14209538 B |        1.01 |
| Sylvan___    | Asset | 50000   |    55.561 ms |  1.24 |  33 |  599.0 | 1111.2 |  14296699 B |        1.01 |
| CsvHelper    | Asset | 50000   |    40.304 ms |  0.90 |  33 |  825.8 |  806.1 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   924.041 ms |  1.00 | 665 |  720.5 |  924.0 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   562.306 ms |  0.61 | 665 | 1184.1 |  562.3 | 280020576 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,467.242 ms |  1.59 | 665 |  453.8 | 1467.2 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   974.308 ms |  1.06 | 665 |  683.4 |  974.3 | 274040304 B |        1.00 |
