```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V74 2.60GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 12.44 GB Available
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
| Sep_                       | Cols  | 50000 |  7.913 ms |  1.00 | 41 | 5278.7 |  158.3 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 13.123 ms |  1.66 | 41 | 3182.8 |  262.5 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.468 ms |  1.70 | 41 | 3101.4 |  269.4 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 15.241 ms |  1.93 | 41 | 2740.6 |  304.8 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 69.581 ms |  8.79 | 41 |  600.3 | 1391.6 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 69.027 ms |  8.72 | 41 |  605.1 | 1380.5 |    1272 B |        4.42 |
