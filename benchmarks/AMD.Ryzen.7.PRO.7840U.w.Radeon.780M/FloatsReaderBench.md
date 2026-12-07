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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.597 ms |  1.00 | 20 | 7825.2 |  103.9 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  4.215 ms |  1.63 | 20 | 4821.1 |  168.6 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  3.185 ms |  1.23 | 20 | 6380.4 |  127.4 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.351 ms |  1.00 | 20 | 6063.2 |  134.1 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  6.271 ms |  1.87 | 20 | 3240.2 |  250.8 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  4.314 ms |  1.29 | 20 | 4710.2 |  172.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.376 ms |  1.00 | 20 |  950.6 |  855.0 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  4.585 ms |  0.21 | 20 | 4432.0 |  183.4 |  96.97 KB |       16.57 |
| Sylvan___ | Floats | 25000 | 78.728 ms |  3.68 | 20 |  258.1 | 3149.1 |  18.63 KB |        3.18 |
| CsvHelper | Floats | 25000 | 33.583 ms |  1.57 | 20 |  605.1 | 1343.3 |   6.09 KB |        1.04 |
