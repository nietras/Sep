```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.12 GB Available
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
| Sep______ | Asset | 50000   |    28.21 ms |  1.00 |  33 | 1180.0 |  564.1 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.36 ms |  0.44 |  33 | 2692.5 |  247.2 |  13.55 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    52.77 ms |  1.87 |  33 |  630.7 | 1055.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    36.03 ms |  1.28 |  33 |  923.8 |  720.5 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   628.95 ms |  1.00 | 665 | 1058.6 |  629.0 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   298.68 ms |  0.48 | 665 | 2229.2 |  298.7 | 270.77 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 1,088.00 ms |  1.74 | 665 |  612.0 | 1088.0 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   768.68 ms |  1.23 | 665 |  866.2 |  768.7 | 261.35 MB |        1.00 |
