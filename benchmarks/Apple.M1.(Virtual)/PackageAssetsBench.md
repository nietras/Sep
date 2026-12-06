```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.12 GB Available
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
| Sep______    | Row   | 50000   |     3.553 ms |  1.00 |  29 | 8185.2 |   71.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.923 ms |  1.11 |  29 | 7414.3 |   78.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.348 ms |  0.95 |  29 | 8688.0 |   67.0 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.464 ms |  6.35 |  29 | 1294.8 |  449.3 |      7476 B |       25.96 |
| CsvHelper    | Row   | 50000   |     7.370 ms |  2.08 |  29 | 3946.7 |  147.4 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.443 ms |  1.00 |  29 | 6546.2 |   88.9 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     4.865 ms |  1.10 |  29 | 5978.9 |   97.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.809 ms |  5.14 |  29 | 1275.2 |  456.2 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    17.435 ms |  3.93 |  29 | 1668.3 |  348.7 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    40.746 ms |  1.00 |  29 |  713.8 |  814.9 |  14133814 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    35.974 ms |  0.88 |  29 |  808.5 |  719.5 |  14253008 B |        1.01 |
| Sylvan___    | Asset | 50000   |    64.134 ms |  1.58 |  29 |  453.5 | 1282.7 |  14296201 B |        1.01 |
| CsvHelper    | Asset | 50000   |    45.561 ms |  1.12 |  29 |  638.4 |  911.2 |  15112555 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   711.334 ms |  1.00 | 581 |  818.0 |  711.3 | 273069464 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   459.259 ms |  0.65 | 581 | 1267.0 |  459.3 | 284202344 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,152.363 ms |  1.62 | 581 |  504.9 | 1152.4 | 273228688 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   752.526 ms |  1.06 | 581 |  773.2 |  752.5 | 274047160 B |        1.00 |
