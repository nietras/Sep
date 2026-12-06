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
Quotes=True  Reader=String  

```
| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.350 ms |  1.00 |  33 | 6220.6 |  107.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.407 ms |  1.01 |  33 | 6155.2 |  108.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.169 ms |  1.34 |  33 | 4642.7 |  143.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    20.811 ms |  3.89 |  33 | 1599.2 |  416.2 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    10.993 ms |  2.05 |  33 | 3027.7 |  219.9 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.616 ms |  1.00 |  33 | 5030.3 |  132.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     9.302 ms |  1.41 |  33 | 3577.9 |  186.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.768 ms |  3.59 |  33 | 1400.3 |  475.4 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    26.162 ms |  3.96 |  33 | 1272.2 |  523.2 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    43.642 ms |  1.00 |  33 |  762.6 |  872.8 |  14133169 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    33.684 ms |  0.77 |  33 |  988.1 |  673.7 |  14309051 B |        1.01 |
| Sylvan___    | Asset | 50000   |    62.644 ms |  1.44 |  33 |  531.3 | 1252.9 |  14296219 B |        1.01 |
| CsvHelper    | Asset | 50000   |    53.541 ms |  1.23 |  33 |  621.6 | 1070.8 |  15112460 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   777.393 ms |  1.00 | 665 |  856.5 |  777.4 | 273069168 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   494.332 ms |  0.64 | 665 | 1346.9 |  494.3 | 284027648 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,232.204 ms |  1.59 | 665 |  540.3 | 1232.2 | 273228584 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   904.741 ms |  1.16 | 665 |  735.9 |  904.7 | 274047152 B |        1.00 |
