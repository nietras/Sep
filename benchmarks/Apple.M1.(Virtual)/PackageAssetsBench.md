```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.07 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     3.442 ms |  1.00 |  29 | 8451.2 |   68.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.572 ms |  1.04 |  29 | 8143.8 |   71.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.691 ms |  1.07 |  29 | 7879.6 |   73.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.620 ms |  6.58 |  29 | 1285.9 |  452.4 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |     8.004 ms |  2.33 |  29 | 3634.1 |  160.1 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     5.218 ms |  1.00 |  29 | 5573.8 |  104.4 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     5.515 ms |  1.06 |  29 | 5273.6 |  110.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.725 ms |  4.37 |  29 | 1279.9 |  454.5 |      7481 B |       25.98 |
| CsvHelper    | Cols  | 50000   |    22.964 ms |  4.42 |  29 | 1266.6 |  459.3 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    43.658 ms |  1.00 |  29 |  666.2 |  873.2 |  14133301 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    37.622 ms |  0.86 |  29 |  773.1 |  752.4 |  14294707 B |        1.01 |
| Sylvan___    | Asset | 50000   |    69.978 ms |  1.60 |  29 |  415.6 | 1399.6 |  14296138 B |        1.01 |
| CsvHelper    | Asset | 50000   |    45.550 ms |  1.04 |  29 |  638.6 |  911.0 |  15113267 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   817.403 ms |  1.00 | 581 |  711.9 |  817.4 | 273069240 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   629.175 ms |  0.77 | 581 |  924.8 |  629.2 | 282665568 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,389.456 ms |  1.71 | 581 |  418.8 | 1389.5 | 273230224 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   899.835 ms |  1.11 | 581 |  646.6 |  899.8 | 274047176 B |        1.00 |
