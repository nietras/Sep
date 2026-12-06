```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.59 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.73 ms |  1.00 |  33 |  882.2 |  754.6 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    15.77 ms |  0.42 |  33 | 2111.1 |  315.3 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.78 ms |  1.50 |  33 |  586.2 | 1135.5 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.25 ms |  1.54 |  33 |  571.4 | 1164.9 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   752.19 ms |  1.00 | 665 |  885.1 |  752.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   241.21 ms |  0.32 | 665 | 2760.3 |  241.2 | 263.91 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 1,137.86 ms |  1.51 | 665 |  585.1 | 1137.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,135.76 ms |  1.51 | 665 |  586.2 | 1135.8 | 261.35 MB |        1.00 |
