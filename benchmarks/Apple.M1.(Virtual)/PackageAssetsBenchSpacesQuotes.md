```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.12 GB Available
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
| Sep_                       | Cols  | 50000 |  7.300 ms |  1.00 | 41 | 5708.7 |  146.0 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 11.042 ms |  1.51 | 41 | 3774.1 |  220.8 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.636 ms |  1.87 | 41 | 3056.3 |  272.7 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 14.510 ms |  1.99 | 41 | 2872.2 |  290.2 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 63.024 ms |  8.63 | 41 |  661.2 | 1260.5 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 65.986 ms |  9.04 | 41 |  631.6 | 1319.7 |    1272 B |        4.42 |
