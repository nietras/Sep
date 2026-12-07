```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9711)
AMD Ryzen 7 PRO 7840U w/ Radeon 780M Graphics 3.29GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.67 GB Total, 23.5 GB Available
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
| Sep______    | Row   | 50000   |     3.516 ms |  1.00 |  29 | 8300.2 |   70.3 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.491 ms |  0.99 |  29 | 8359.4 |   69.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.688 ms |  1.05 |  29 | 7912.2 |   73.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |     4.429 ms |  1.26 |  29 | 6589.0 |   88.6 |      8659 B |       30.07 |
| CsvHelper    | Row   | 50000   |     4.847 ms |  1.38 |  29 | 6021.1 |   96.9 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.777 ms |  1.00 |  29 | 6108.6 |   95.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     6.019 ms |  1.26 |  29 | 4847.9 |  120.4 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |     7.777 ms |  1.63 |  29 | 3752.2 |  155.5 |      8660 B |       30.07 |
| CsvHelper    | Cols  | 50000   |    22.784 ms |  4.77 |  29 | 1280.8 |  455.7 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    60.142 ms |  1.00 |  29 |  485.2 | 1202.8 |  14133635 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    35.279 ms |  0.59 |  29 |  827.2 |  705.6 |  14250084 B |        1.01 |
| Sylvan___    | Asset | 50000   |    56.873 ms |  0.96 |  29 |  513.1 | 1137.5 |  14298276 B |        1.01 |
| CsvHelper    | Asset | 50000   |    55.652 ms |  0.94 |  29 |  524.3 | 1113.0 |  15113910 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   985.688 ms |  1.00 | 583 |  592.3 |  985.7 | 273071408 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   492.661 ms |  0.50 | 583 | 1185.0 |  492.7 | 274004768 B |        1.00 |
| Sylvan___    | Asset | 1000000 | 1,171.731 ms |  1.19 | 583 |  498.2 | 1171.7 | 273230096 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,160.466 ms |  1.18 | 583 |  503.1 | 1160.5 | 274047880 B |        1.00 |
