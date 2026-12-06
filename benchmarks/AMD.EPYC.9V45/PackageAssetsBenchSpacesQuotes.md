```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.26GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.28 GB Available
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
| Sep_                       | Cols  | 50000 |  5.101 ms |  1.00 | 41 | 8170.5 |  102.0 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  8.469 ms |  1.66 | 41 | 4920.6 |  169.4 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 |  9.838 ms |  1.93 | 41 | 4236.1 |  196.8 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 10.670 ms |  2.09 | 41 | 3905.7 |  213.4 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 41.810 ms |  8.20 | 41 |  996.8 |  836.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 46.421 ms |  9.10 | 41 |  897.8 |  928.4 |    1272 B |        4.42 |
