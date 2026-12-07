```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9711)
AMD Ryzen 7 PRO 7840U w/ Radeon 780M Graphics 3.29GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.67 GB Total, 23.5 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    38.21 ms |  1.00 |  33 |  873.6 |  764.1 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.60 ms |  0.33 |  33 | 2648.8 |  252.0 |  13.57 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    61.24 ms |  1.60 |  33 |  545.0 | 1224.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    42.37 ms |  1.11 |  33 |  787.8 |  847.4 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   760.21 ms |  1.00 | 667 |  878.3 |  760.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   363.43 ms |  0.48 | 667 | 1837.2 |  363.4 | 261.77 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 1,237.52 ms |  1.63 | 667 |  539.6 | 1237.5 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   904.66 ms |  1.19 | 667 |  738.1 |  904.7 | 261.35 MB |        1.00 |
