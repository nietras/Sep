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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.568 ms |  1.00 | 20 | 7894.8 |  102.7 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 20.213 ms |  7.87 | 20 | 1002.9 |  808.5 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  4.508 ms |  1.76 | 20 | 4496.5 |  180.3 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.547 ms |  1.00 | 20 | 5715.7 |  141.9 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 22.214 ms |  6.27 | 20 |  912.6 |  888.6 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  5.320 ms |  1.50 | 20 | 3810.2 |  212.8 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 18.022 ms |  1.00 | 20 | 1124.9 |  720.9 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 | 12.184 ms |  0.68 | 20 | 1663.8 |  487.4 |  50.73 KB |        8.67 |
| Sylvan___ | Floats | 25000 | 72.165 ms |  4.00 | 20 |  280.9 | 2886.6 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 34.194 ms |  1.90 | 20 |  592.9 | 1367.7 |   6.09 KB |        1.04 |
