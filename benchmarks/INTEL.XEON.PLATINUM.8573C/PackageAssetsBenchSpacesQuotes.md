```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
INTEL XEON PLATINUM 8573C 2.30GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.55 GB Available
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
| Sep_                       | Cols  | 50000 |  9.846 ms |  1.00 | 41 | 4242.2 |  196.9 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 14.673 ms |  1.49 | 41 | 2846.7 |  293.5 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 15.802 ms |  1.61 | 41 | 2643.3 |  316.0 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 19.157 ms |  1.95 | 41 | 2180.4 |  383.1 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 76.863 ms |  7.81 | 41 |  543.4 | 1537.3 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 83.930 ms |  8.53 | 41 |  497.7 | 1678.6 |    1272 B |        4.42 |
