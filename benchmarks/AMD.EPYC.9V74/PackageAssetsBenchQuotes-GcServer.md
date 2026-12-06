```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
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
| Sep______ | Asset | 50000   |    30.59 ms |  1.00 |  33 | 1091.0 |  611.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.96 ms |  0.56 |  33 | 1968.4 |  339.1 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    50.66 ms |  1.66 |  33 |  658.9 | 1013.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    37.53 ms |  1.23 |  33 |  889.4 |  750.5 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   631.14 ms |  1.00 | 667 | 1057.9 |  631.1 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   337.41 ms |  0.53 | 667 | 1978.9 |  337.4 |  264.3 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 1,021.09 ms |  1.62 | 667 |  653.9 | 1021.1 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   738.77 ms |  1.17 | 667 |  903.8 |  738.8 | 261.35 MB |        1.00 |
