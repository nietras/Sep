```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.29 GB Available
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
| Sep______ | Asset | 50000   |  26.14 ms |  1.00 |  29 | 1112.9 |  522.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  14.42 ms |  0.55 |  29 | 2017.0 |  288.4 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  34.29 ms |  1.32 |  29 |  848.2 |  685.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  28.36 ms |  1.09 |  29 | 1025.6 |  567.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 525.98 ms |  1.00 | 581 | 1106.3 |  526.0 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 299.66 ms |  0.57 | 581 | 1941.8 |  299.7 | 269.58 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 694.73 ms |  1.32 | 581 |  837.6 |  694.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 572.54 ms |  1.09 | 581 | 1016.3 |  572.5 | 261.35 MB |        1.00 |
