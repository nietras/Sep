```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.13 GB Available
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
| Sep_                       | Cols  | 50000 |  7.873 ms |  1.00 | 41 | 5293.2 |  157.5 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 11.865 ms |  1.51 | 41 | 3512.2 |  237.3 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 16.869 ms |  2.14 | 41 | 2470.4 |  337.4 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 16.274 ms |  2.07 | 41 | 2560.8 |  325.5 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 73.704 ms |  9.36 | 41 |  565.4 | 1474.1 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 72.642 ms |  9.23 | 41 |  573.7 | 1452.8 |    1264 B |        4.39 |
