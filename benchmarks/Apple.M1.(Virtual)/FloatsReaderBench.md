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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.444 ms |  1.00 | 20 | 8294.0 |   97.8 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 18.994 ms |  7.77 | 20 | 1067.3 |  759.8 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  4.116 ms |  1.68 | 20 | 4924.6 |  164.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.363 ms |  1.00 | 20 | 6028.4 |  134.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 21.193 ms |  6.30 | 20 |  956.5 |  847.7 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  5.078 ms |  1.51 | 20 | 3992.4 |  203.1 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 15.343 ms |  1.00 | 20 | 1321.2 |  613.7 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.750 ms |  0.44 | 20 | 3003.5 |  270.0 |  58.24 KB |        9.95 |
| Sylvan___ | Floats | 25000 | 68.445 ms |  4.46 | 20 |  296.2 | 2737.8 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 31.683 ms |  2.06 | 20 |  639.8 | 1267.3 |   6.09 KB |        1.04 |
