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
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  15.995 ms |  1.00 |  33 | 2086.7 |  319.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   4.481 ms |  0.28 |  33 | 7448.3 |   89.6 |  13.64 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  26.885 ms |  1.68 |  33 | 1241.5 |  537.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  19.492 ms |  1.22 |  33 | 1712.4 |  389.8 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 324.236 ms |  1.00 | 667 | 2059.3 |  324.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |  74.284 ms |  0.23 | 667 | 8988.5 |   74.3 |  261.6 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 559.313 ms |  1.73 | 667 | 1193.8 |  559.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 392.269 ms |  1.21 | 667 | 1702.2 |  392.3 | 261.35 MB |        1.00 |
