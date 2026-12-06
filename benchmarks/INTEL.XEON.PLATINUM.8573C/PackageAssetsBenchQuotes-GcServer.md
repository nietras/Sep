```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
INTEL XEON PLATINUM 8573C 2.30GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.55 GB Available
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
| Sep______ | Asset | 50000   |    36.25 ms |  1.00 |  33 |  920.8 |  725.0 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    17.45 ms |  0.48 |  33 | 1912.3 |  349.1 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    60.52 ms |  1.67 |  33 |  551.6 | 1210.3 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    38.85 ms |  1.07 |  33 |  859.2 |  776.9 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   729.90 ms |  1.00 | 667 |  914.8 |  729.9 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   328.08 ms |  0.45 | 667 | 2035.2 |  328.1 | 267.28 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,192.08 ms |  1.63 | 667 |  560.1 | 1192.1 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   754.19 ms |  1.03 | 667 |  885.3 |  754.2 | 261.35 MB |        1.00 |
