```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.07 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    38.19 ms |  1.00 |  33 |  871.6 |  763.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.88 ms |  0.45 |  33 | 1971.4 |  337.6 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    63.73 ms |  1.68 |  33 |  522.2 | 1274.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    41.03 ms |  1.08 |  33 |  811.2 |  820.5 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   752.05 ms |  1.00 | 665 |  885.3 |  752.1 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   359.60 ms |  0.49 | 665 | 1851.5 |  359.6 | 271.03 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 1,174.01 ms |  1.59 | 665 |  567.1 | 1174.0 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   813.91 ms |  1.10 | 665 |  818.0 |  813.9 | 261.35 MB |        1.00 |
