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
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  26.20 ms |  1.00 |  29 | 1110.1 |  524.0 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  13.98 ms |  0.54 |  29 | 2080.6 |  279.6 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  34.47 ms |  1.32 |  29 |  843.8 |  689.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  28.61 ms |  1.10 |  29 | 1016.6 |  572.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 539.94 ms |  1.00 | 581 | 1077.7 |  539.9 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 307.20 ms |  0.57 | 581 | 1894.1 |  307.2 | 268.74 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 701.63 ms |  1.30 | 581 |  829.3 |  701.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 581.39 ms |  1.08 | 581 | 1000.8 |  581.4 | 261.35 MB |        1.00 |
