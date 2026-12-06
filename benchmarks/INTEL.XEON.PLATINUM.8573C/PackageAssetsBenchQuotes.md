```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
INTEL XEON PLATINUM 8573C 2.30GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.55 GB Available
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
| Sep______    | Row   | 50000   |     7.035 ms |  1.00 |  33 | 4744.7 |  140.7 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     6.962 ms |  0.99 |  33 | 4794.0 |  139.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.143 ms |  1.02 |  33 | 4673.1 |  142.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    25.056 ms |  3.56 |  33 | 1332.1 |  501.1 |      8671 B |       30.11 |
| CsvHelper    | Row   | 50000   |     7.315 ms |  1.04 |  33 | 4562.9 |  146.3 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     8.565 ms |  1.00 |  33 | 3897.2 |  171.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    10.476 ms |  1.22 |  33 | 3186.1 |  209.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    27.286 ms |  3.19 |  33 | 1223.3 |  545.7 |      8672 B |       30.11 |
| CsvHelper    | Cols  | 50000   |    24.521 ms |  2.86 |  33 | 1361.2 |  490.4 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    46.849 ms |  1.00 |  33 |  712.4 |  937.0 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    28.385 ms |  0.61 |  33 | 1175.9 |  567.7 |  14201092 B |        1.00 |
| Sylvan___    | Asset | 50000   |    58.142 ms |  1.25 |  33 |  574.1 | 1162.8 |  14296699 B |        1.01 |
| CsvHelper    | Asset | 50000   |    46.693 ms |  1.00 |  33 |  714.8 |  933.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,094.645 ms |  1.00 | 667 |  610.0 | 1094.6 | 273061048 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   643.183 ms |  0.59 | 667 | 1038.1 |  643.2 | 281456416 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,547.898 ms |  1.42 | 667 |  431.4 | 1547.9 | 273225608 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,080.465 ms |  0.99 | 667 |  618.0 | 1080.5 | 274040304 B |        1.00 |
