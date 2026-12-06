```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.26 GB Available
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
| Sep______ | Asset | 50000   |    31.48 ms |  1.00 |  33 | 1057.2 |  629.6 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    17.05 ms |  0.54 |  33 | 1951.6 |  341.1 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    50.20 ms |  1.60 |  33 |  663.0 | 1003.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    32.77 ms |  1.04 |  33 | 1015.6 |  655.4 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   618.25 ms |  1.00 | 665 | 1076.9 |  618.3 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   332.93 ms |  0.54 | 665 | 1999.8 |  332.9 | 265.16 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,019.01 ms |  1.65 | 665 |  653.4 | 1019.0 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   664.00 ms |  1.07 | 665 | 1002.7 |  664.0 | 261.35 MB |        1.00 |
