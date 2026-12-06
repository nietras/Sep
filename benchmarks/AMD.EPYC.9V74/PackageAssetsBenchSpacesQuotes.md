```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.26 GB Available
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
| Sep_                       | Cols  | 50000 |  8.312 ms |  1.00 | 41 | 5013.8 |  166.2 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 12.684 ms |  1.53 | 41 | 3285.5 |  253.7 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 14.309 ms |  1.72 | 41 | 2912.5 |  286.2 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 16.252 ms |  1.96 | 41 | 2564.3 |  325.0 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 63.068 ms |  7.59 | 41 |  660.8 | 1261.4 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 65.445 ms |  7.87 | 41 |  636.8 | 1308.9 |    1272 B |        4.42 |
