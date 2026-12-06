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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.892 ms |  1.00 |  33 | 5648.9 |  117.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     6.078 ms |  1.03 |  33 | 5476.0 |  121.6 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     6.498 ms |  1.10 |  33 | 5121.7 |  130.0 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.793 ms |  3.36 |  33 | 1681.5 |  395.9 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |     6.420 ms |  1.09 |  33 | 5183.8 |  128.4 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.144 ms |  1.00 |  33 | 4658.6 |  142.9 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     9.041 ms |  1.27 |  33 | 3681.2 |  180.8 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.379 ms |  3.13 |  33 | 1487.2 |  447.6 |      8669 B |       30.10 |
| CsvHelper    | Cols  | 50000   |    21.230 ms |  2.97 |  33 | 1567.7 |  424.6 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    42.073 ms |  1.00 |  33 |  791.1 |  841.5 |  14132793 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    26.189 ms |  0.62 |  33 | 1270.9 |  523.8 |  14191784 B |        1.00 |
| Sylvan___    | Asset | 50000   |    60.041 ms |  1.43 |  33 |  554.3 | 1200.8 |  14297125 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.314 ms |  1.03 |  33 |  768.4 |  866.3 |  15112858 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   831.089 ms |  1.00 | 665 |  801.1 |  831.1 | 273067320 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   500.459 ms |  0.60 | 665 | 1330.4 |  500.5 | 281338984 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,216.804 ms |  1.46 | 665 |  547.2 | 1216.8 | 273228760 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   863.328 ms |  1.04 | 665 |  771.2 |  863.3 | 274046920 B |        1.00 |
