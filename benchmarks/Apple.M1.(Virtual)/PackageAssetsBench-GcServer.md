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
WarmupCount=6  Quotes=False  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    26.09 ms |  1.00 |  29 | 1114.7 |  521.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.33 ms |  0.63 |  29 | 1781.5 |  326.5 |  13.58 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    52.00 ms |  2.00 |  29 |  559.3 | 1040.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    37.44 ms |  1.44 |  29 |  776.9 |  748.7 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   716.48 ms |  1.00 | 581 |  812.1 |  716.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   317.34 ms |  0.45 | 581 | 1833.6 |  317.3 | 274.95 MB |        1.06 |
| Sylvan___ | Asset | 1000000 | 1,121.53 ms |  1.60 | 581 |  518.8 | 1121.5 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   615.28 ms |  0.88 | 581 |  945.7 |  615.3 | 261.35 MB |        1.00 |
