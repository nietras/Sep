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
| Sep_                       | Cols  | 50000 |  8.026 ms |  1.00 | 41 | 5204.1 |  160.5 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 12.606 ms |  1.57 | 41 | 3313.6 |  252.1 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.519 ms |  1.68 | 41 | 3089.7 |  270.4 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 15.218 ms |  1.90 | 41 | 2744.8 |  304.4 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 68.983 ms |  8.60 | 41 |  605.5 | 1379.7 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 71.875 ms |  8.96 | 41 |  581.1 | 1437.5 |    1264 B |        4.39 |
