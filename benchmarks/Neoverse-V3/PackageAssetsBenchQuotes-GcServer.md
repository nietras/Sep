```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-V3, 4 physical cores
Memory: 15.57 GB Total, 11.61 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  27.96 ms |  1.00 |  33 | 1190.4 |  559.2 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  12.91 ms |  0.46 |  33 | 2577.4 |  258.3 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  42.10 ms |  1.51 |  33 |  790.5 |  842.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  43.62 ms |  1.56 |  33 |  762.9 |  872.5 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 590.51 ms |  1.00 | 665 | 1127.5 |  590.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 235.93 ms |  0.40 | 665 | 2822.0 |  235.9 | 262.46 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 864.62 ms |  1.46 | 665 |  770.0 |  864.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 877.09 ms |  1.49 | 665 |  759.1 |  877.1 | 261.35 MB |        1.00 |
