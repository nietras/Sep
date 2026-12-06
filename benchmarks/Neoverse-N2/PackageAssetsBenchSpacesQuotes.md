```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.59 GB Available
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
| Sep_                       | Cols  | 50000 | 11.18 ms |  1.00 | 41 | 3726.3 |  223.7 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.73 ms |  1.41 | 41 | 2648.7 |  314.7 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 18.40 ms |  1.64 | 41 | 2265.3 |  367.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 20.09 ms |  1.80 | 41 | 2074.3 |  401.8 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 76.03 ms |  6.80 | 41 |  548.1 | 1520.6 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 81.92 ms |  7.32 | 41 |  508.7 | 1638.3 |    1264 B |        4.39 |
