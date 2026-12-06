```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.29 GB Available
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
| Sep_                       | Cols  | 50000 |  8.246 ms |  1.00 | 41 | 5053.9 |  164.9 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 12.560 ms |  1.52 | 41 | 3318.0 |  251.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 14.407 ms |  1.75 | 41 | 2892.6 |  288.1 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 16.325 ms |  1.98 | 41 | 2552.7 |  326.5 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 61.241 ms |  7.43 | 41 |  680.5 | 1224.8 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 67.589 ms |  8.20 | 41 |  616.6 | 1351.8 |    1264 B |        4.39 |
