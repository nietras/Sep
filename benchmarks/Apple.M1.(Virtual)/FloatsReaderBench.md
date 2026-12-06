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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.901 ms |  1.00 | 20 | 6987.6 |  116.0 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 20.791 ms |  7.21 | 20 |  975.0 |  831.7 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  4.548 ms |  1.58 | 20 | 4457.8 |  181.9 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.865 ms |  1.00 | 20 | 5244.7 |  154.6 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 24.001 ms |  6.24 | 20 |  844.6 |  960.0 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  5.677 ms |  1.48 | 20 | 3571.1 |  227.1 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 18.377 ms |  1.00 | 20 | 1103.1 |  735.1 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 | 11.201 ms |  0.61 | 20 | 1809.8 |  448.0 |  52.33 KB |        8.94 |
| Sylvan___ | Floats | 25000 | 80.894 ms |  4.41 | 20 |  250.6 | 3235.8 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 37.691 ms |  2.05 | 20 |  537.8 | 1507.6 |   6.09 KB |        1.04 |
