```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9711)
AMD Ryzen 7 PRO 7840U w/ Radeon 780M Graphics 3.29GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.67 GB Total, 23.5 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  32.345 ms |  1.00 |  29 |  902.2 |  646.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   9.875 ms |  0.31 |  29 | 2955.1 |  197.5 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  40.987 ms |  1.27 |  29 |  712.0 |  819.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  36.963 ms |  1.14 |  29 |  789.5 |  739.3 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 673.505 ms |  1.00 | 583 |  866.8 |  673.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 210.313 ms |  0.31 | 583 | 2775.8 |  210.3 | 261.58 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 851.354 ms |  1.27 | 583 |  685.7 |  851.4 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 920.792 ms |  1.37 | 583 |  634.0 |  920.8 | 261.35 MB |        1.00 |
