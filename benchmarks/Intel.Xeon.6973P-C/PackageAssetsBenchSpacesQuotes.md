```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6973P-C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.15 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  7.364 ms |  1.00 | 41 | 5659.3 |  147.3 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 12.143 ms |  1.65 | 41 | 3432.0 |  242.9 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.546 ms |  1.84 | 41 | 3076.5 |  270.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 15.311 ms |  2.08 | 41 | 2721.8 |  306.2 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 63.398 ms |  8.62 | 41 |  657.3 | 1268.0 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 69.315 ms |  9.42 | 41 |  601.2 | 1386.3 |    1264 B |        4.39 |
