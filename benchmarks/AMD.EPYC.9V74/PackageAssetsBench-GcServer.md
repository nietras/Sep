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
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  26.35 ms |  1.00 |  29 | 1107.5 |  527.0 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  14.44 ms |  0.55 |  29 | 2021.3 |  288.7 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  35.03 ms |  1.34 |  29 |  833.0 |  700.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  31.00 ms |  1.18 |  29 |  941.4 |  620.0 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 540.98 ms |  1.00 | 583 | 1079.1 |  541.0 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 307.40 ms |  0.57 | 583 | 1899.1 |  307.4 | 272.07 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 692.61 ms |  1.28 | 583 |  842.9 |  692.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 631.82 ms |  1.17 | 583 |  924.0 |  631.8 | 261.35 MB |        1.00 |
