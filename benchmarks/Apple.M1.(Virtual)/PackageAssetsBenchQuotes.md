```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.13 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.705 ms |  1.00 |  33 | 5834.1 |  114.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.758 ms |  1.01 |  33 | 5780.1 |  115.2 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.940 ms |  1.39 |  33 | 4191.9 |  158.8 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.597 ms |  3.96 |  33 | 1472.9 |  451.9 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    12.818 ms |  2.25 |  33 | 2596.6 |  256.4 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.150 ms |  1.00 |  33 | 4654.8 |  143.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     9.775 ms |  1.37 |  33 | 3404.9 |  195.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    26.267 ms |  3.68 |  33 | 1267.1 |  525.3 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    28.046 ms |  3.93 |  33 | 1186.7 |  560.9 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    45.565 ms |  1.00 |  33 |  730.4 |  911.3 |  14133313 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    41.052 ms |  0.90 |  33 |  810.7 |  821.0 |  14210048 B |        1.01 |
| Sylvan___    | Asset | 50000   |    69.864 ms |  1.54 |  33 |  476.4 | 1397.3 |  14296091 B |        1.01 |
| CsvHelper    | Asset | 50000   |    55.590 ms |  1.22 |  33 |  598.7 | 1111.8 |  15113000 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   878.329 ms |  1.00 | 665 |  758.0 |  878.3 | 273069464 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   656.867 ms |  0.75 | 665 | 1013.6 |  656.9 | 284255224 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,363.266 ms |  1.56 | 665 |  488.4 | 1363.3 | 273228760 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,012.246 ms |  1.16 | 665 |  657.7 | 1012.2 | 274052896 B |        1.00 |
