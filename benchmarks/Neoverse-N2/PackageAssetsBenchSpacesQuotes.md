```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.62 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean     | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |---------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 | 11.04 ms |  1.00 | 41 | 3775.4 |  220.8 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.41 ms |  1.40 | 41 | 2704.3 |  308.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 18.19 ms |  1.65 | 41 | 2290.5 |  363.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 19.79 ms |  1.79 | 41 | 2106.1 |  395.8 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 74.79 ms |  6.78 | 41 |  557.2 | 1495.9 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 81.12 ms |  7.35 | 41 |  513.7 | 1622.4 |    1272 B |        4.42 |
