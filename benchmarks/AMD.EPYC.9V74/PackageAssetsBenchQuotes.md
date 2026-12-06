```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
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
| Sep______    | Row   | 50000   |     5.925 ms |  1.00 |  33 | 5633.2 |  118.5 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.991 ms |  1.01 |  33 | 5570.9 |  119.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     6.244 ms |  1.05 |  33 | 5345.7 |  124.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.556 ms |  3.30 |  33 | 1706.7 |  391.1 |      8668 B |       30.10 |
| CsvHelper    | Row   | 50000   |     6.330 ms |  1.07 |  33 | 5273.2 |  126.6 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.073 ms |  1.00 |  33 | 4719.0 |  141.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     8.990 ms |  1.27 |  33 | 3712.7 |  179.8 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.497 ms |  3.18 |  33 | 1483.6 |  449.9 |      8669 B |       30.10 |
| CsvHelper    | Cols  | 50000   |    22.590 ms |  3.19 |  33 | 1477.5 |  451.8 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    42.360 ms |  1.00 |  33 |  788.0 |  847.2 |  14132795 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    28.446 ms |  0.67 |  33 | 1173.4 |  568.9 |  14195482 B |        1.00 |
| Sylvan___    | Asset | 50000   |    58.443 ms |  1.38 |  33 |  571.1 | 1168.9 |  14297091 B |        1.01 |
| CsvHelper    | Asset | 50000   |    45.869 ms |  1.08 |  33 |  727.7 |  917.4 |  15112653 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   913.205 ms |  1.00 | 667 |  731.2 |  913.2 | 273068584 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   549.542 ms |  0.60 | 667 | 1215.0 |  549.5 | 283259928 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,223.430 ms |  1.34 | 667 |  545.8 | 1223.4 | 273228840 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   960.128 ms |  1.05 | 667 |  695.4 |  960.1 | 274046672 B |        1.00 |
