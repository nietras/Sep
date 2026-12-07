```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 54.23 GB Available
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
| Sep______    | Row   | 50000   |   1.062 ms |  1.00 |  29 | 27489.5 |   21.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   1.088 ms |  1.02 |  29 | 26828.9 |   21.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   1.323 ms |  1.25 |  29 | 22063.8 |   26.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   1.828 ms |  1.72 |  29 | 15967.0 |   36.6 |      8657 B |       30.06 |
| CsvHelper    | Row   | 50000   |   1.671 ms |  1.57 |  29 | 17465.6 |   33.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   1.611 ms |  1.00 |  29 | 18119.1 |   32.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   2.253 ms |  1.40 |  29 | 12951.3 |   45.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   3.152 ms |  1.96 |  29 |  9257.2 |   63.0 |      8658 B |       30.06 |
| CsvHelper    | Cols  | 50000   |  10.041 ms |  6.23 |  29 |  2906.3 |  200.8 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  19.662 ms |  1.00 |  29 |  1484.1 |  393.2 |  14132415 B |        1.00 |
| Sep_MT___    | Asset | 50000   |   8.240 ms |  0.42 |  29 |  3541.6 |  164.8 |  14304020 B |        1.01 |
| Sylvan___    | Asset | 50000   |  25.686 ms |  1.31 |  29 |  1136.1 |  513.7 |  14296780 B |        1.01 |
| CsvHelper    | Asset | 50000   |  23.284 ms |  1.18 |  29 |  1253.3 |  465.7 |  15111684 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 396.801 ms |  1.00 | 583 |  1471.2 |  396.8 | 273063080 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 170.291 ms |  0.43 | 583 |  3428.1 |  170.3 | 275398348 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 476.617 ms |  1.20 | 583 |  1224.8 |  476.6 | 273226592 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 448.415 ms |  1.13 | 583 |  1301.9 |  448.4 | 274041960 B |        1.00 |
