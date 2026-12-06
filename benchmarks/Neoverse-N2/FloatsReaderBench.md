```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.59 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  3.399 ms |  1.00 | 20 | 5963.7 |  136.0 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.107 ms |  6.80 | 20 |  877.3 |  924.3 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.399 ms |  2.47 | 20 | 2413.6 |  336.0 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.570 ms |  1.00 | 20 | 4435.9 |  182.8 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.101 ms |  5.71 | 20 |  776.7 | 1044.0 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.664 ms |  2.12 | 20 | 2097.6 |  386.6 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.126 ms |  1.00 | 20 |  959.6 |  845.0 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.625 ms |  0.31 | 20 | 3059.8 |  265.0 |  56.37 KB |        9.63 |
| Sylvan___ | Floats | 25000 | 87.140 ms |  4.12 | 20 |  232.6 | 3485.6 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.303 ms |  1.81 | 20 |  529.3 | 1532.1 |   6.09 KB |        1.04 |
