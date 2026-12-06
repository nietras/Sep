```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.26GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.28 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  21.12 ms |  1.00 |  29 | 1377.2 |  422.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  10.11 ms |  0.48 |  29 | 2877.7 |  202.1 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  26.62 ms |  1.26 |  29 | 1092.5 |  532.5 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  22.13 ms |  1.05 |  29 | 1314.4 |  442.6 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 391.45 ms |  1.00 | 581 | 1486.5 |  391.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 189.34 ms |  0.48 | 581 | 3073.3 |  189.3 | 270.15 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 561.92 ms |  1.44 | 581 | 1035.5 |  561.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 444.61 ms |  1.14 | 581 | 1308.7 |  444.6 | 261.35 MB |        1.00 |
