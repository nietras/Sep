```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.13 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    30.67 ms |  1.00 |  29 |  948.3 |  613.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    18.91 ms |  0.62 |  29 | 1537.9 |  378.3 |  13.59 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    64.91 ms |  2.14 |  29 |  448.1 | 1298.2 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    36.09 ms |  1.19 |  29 |  805.9 |  721.8 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   554.90 ms |  1.00 | 581 | 1048.6 |  554.9 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   287.89 ms |  0.52 | 581 | 2021.1 |  287.9 | 270.99 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 1,170.88 ms |  2.11 | 581 |  497.0 | 1170.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   744.63 ms |  1.34 | 581 |  781.4 |  744.6 | 261.35 MB |        1.00 |
