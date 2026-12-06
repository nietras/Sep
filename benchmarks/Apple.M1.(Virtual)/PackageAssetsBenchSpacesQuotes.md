```

BenchmarkDotNet v0.16.0-preview.2, macOS Tahoe 26.7.2 (25G332) [Darwin 25.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.07 GB Available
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
| Sep_                       | Cols  | 50000 |  8.945 ms |  1.00 | 41 | 4659.1 |  178.9 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 13.362 ms |  1.50 | 41 | 3118.8 |  267.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 16.823 ms |  1.88 | 41 | 2477.3 |  336.5 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 18.996 ms |  2.13 | 41 | 2193.9 |  379.9 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 77.313 ms |  8.66 | 41 |  539.0 | 1546.3 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 70.938 ms |  7.94 | 41 |  587.5 | 1418.8 |    1272 B |        4.42 |
