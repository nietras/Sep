```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-V3, 4 physical cores
Memory: 15.57 GB Total, 11.61 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), Arm64 RyuJIT armv8.0-a

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  8.492 ms |  1.00 | 41 | 4907.4 |  169.8 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 11.961 ms |  1.41 | 41 | 3484.3 |  239.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 15.412 ms |  1.81 | 41 | 2704.0 |  308.2 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 16.570 ms |  1.95 | 41 | 2515.1 |  331.4 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 57.608 ms |  6.78 | 41 |  723.4 | 1152.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 63.062 ms |  7.43 | 41 |  660.8 | 1261.2 |    1272 B |        4.42 |
