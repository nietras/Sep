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
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  23.159 ms |  1.00 |  29 | 1255.9 |  463.2 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   9.102 ms |  0.39 |  29 | 3195.6 |  182.0 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  39.239 ms |  1.69 |  29 |  741.2 |  784.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  32.021 ms |  1.38 |  29 |  908.3 |  640.4 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 489.361 ms |  1.00 | 581 | 1189.1 |  489.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 162.918 ms |  0.33 | 581 | 3571.6 |  162.9 | 267.55 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 809.692 ms |  1.65 | 581 |  718.6 |  809.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 656.415 ms |  1.34 | 581 |  886.4 |  656.4 | 261.35 MB |        1.00 |
