```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 54.23 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|--------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  13.797 ms |  1.00 |  29 |  2115.0 |  275.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   2.898 ms |  0.21 |  29 | 10068.4 |   58.0 |  13.64 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  18.663 ms |  1.35 |  29 |  1563.6 |  373.3 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  16.366 ms |  1.19 |  29 |  1783.0 |  327.3 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |         |        |           |             |
| Sep______ | Asset | 1000000 | 279.547 ms |  1.00 | 583 |  2088.3 |  279.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |  49.284 ms |  0.18 | 583 | 11845.3 |   49.3 | 261.58 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 376.290 ms |  1.35 | 583 |  1551.4 |  376.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 328.993 ms |  1.18 | 583 |  1774.5 |  329.0 | 261.35 MB |        1.00 |
