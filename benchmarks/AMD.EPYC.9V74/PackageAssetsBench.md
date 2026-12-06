```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.29 GB Available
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
| Sep______    | Row   | 50000   |   2.711 ms |  1.00 |  29 | 10729.5 |   54.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.798 ms |  1.03 |  29 | 10396.9 |   56.0 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   3.005 ms |  1.11 |  29 |  9680.5 |   60.1 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.620 ms |  1.34 |  29 |  8033.7 |   72.4 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   4.091 ms |  1.51 |  29 |  7110.1 |   81.8 |      1264 B |        4.39 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   4.202 ms |  1.00 |  29 |  6922.1 |   84.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.232 ms |  1.25 |  29 |  5559.3 |  104.6 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   6.651 ms |  1.58 |  29 |  4373.1 |  133.0 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  17.429 ms |  4.15 |  29 |  1668.8 |  348.6 |   1262624 B |    4,384.11 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  39.555 ms |  1.00 |  29 |   735.3 |  791.1 |  14133522 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  24.696 ms |  0.62 |  29 |  1177.7 |  493.9 |  14194002 B |        1.00 |
| Sylvan___    | Asset | 50000   |  43.833 ms |  1.11 |  29 |   663.6 |  876.7 |  14297880 B |        1.01 |
| CsvHelper    | Asset | 50000   |  39.831 ms |  1.01 |  29 |   730.2 |  796.6 |  15112845 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 732.819 ms |  1.00 | 581 |   794.0 |  732.8 | 273067608 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 461.388 ms |  0.63 | 581 |  1261.1 |  461.4 | 281475440 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 892.838 ms |  1.22 | 581 |   651.7 |  892.8 | 273228696 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 771.407 ms |  1.05 | 581 |   754.3 |  771.4 | 274045560 B |        1.00 |
