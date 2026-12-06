```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  26.10 ms |  1.00 |  33 | 1275.4 |  521.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  12.04 ms |  0.46 |  33 | 2764.1 |  240.8 |  13.55 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  46.17 ms |  1.77 |  33 |  720.8 |  923.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  25.94 ms |  0.99 |  33 | 1282.8 |  518.9 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 523.61 ms |  1.00 | 665 | 1271.5 |  523.6 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 242.86 ms |  0.46 | 665 | 2741.4 |  242.9 | 267.13 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 947.59 ms |  1.81 | 665 |  702.6 |  947.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 532.14 ms |  1.02 | 665 | 1251.2 |  532.1 | 261.35 MB |        1.00 |
