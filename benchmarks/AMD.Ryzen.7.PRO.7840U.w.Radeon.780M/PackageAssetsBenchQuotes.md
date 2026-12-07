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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.099 ms |  1.00 |  33 | 4701.5 |  142.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.179 ms |  1.01 |  33 | 4649.4 |  143.6 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.507 ms |  1.06 |  33 | 4446.0 |  150.1 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    24.272 ms |  3.42 |  33 | 1375.1 |  485.4 |      8670 B |       30.10 |
| CsvHelper    | Row   | 50000   |     7.504 ms |  1.06 |  33 | 4448.2 |  150.1 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     8.529 ms |  1.00 |  33 | 3913.5 |  170.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    10.660 ms |  1.25 |  33 | 3131.0 |  213.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    27.047 ms |  3.17 |  33 | 1234.0 |  540.9 |      8672 B |       30.11 |
| CsvHelper    | Cols  | 50000   |    27.782 ms |  3.26 |  33 | 1201.4 |  555.6 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    58.199 ms |  1.00 |  33 |  573.5 | 1164.0 |  14134428 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    44.323 ms |  0.76 |  33 |  753.0 |  886.5 |  14268931 B |        1.01 |
| Sylvan___    | Asset | 50000   |    79.884 ms |  1.37 |  33 |  417.8 | 1597.7 |  14297390 B |        1.01 |
| CsvHelper    | Asset | 50000   |    71.917 ms |  1.24 |  33 |  464.1 | 1438.3 |  15113720 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,129.751 ms |  1.00 | 667 |  591.0 | 1129.8 | 273069456 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   673.579 ms |  0.60 | 667 |  991.3 |  673.6 | 275104496 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 1,549.659 ms |  1.37 | 667 |  430.9 | 1549.7 | 273229920 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,210.754 ms |  1.07 | 667 |  551.5 | 1210.8 | 274052112 B |        1.00 |
