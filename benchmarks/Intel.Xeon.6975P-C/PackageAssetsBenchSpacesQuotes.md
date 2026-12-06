```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.64GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.99 GB Available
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
| Sep_                       | Cols  | 50000 |  6.072 ms |  1.00 | 41 | 6863.7 |  121.4 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  9.636 ms |  1.59 | 41 | 4325.0 |  192.7 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 10.587 ms |  1.74 | 41 | 3936.3 |  211.7 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 12.075 ms |  1.99 | 41 | 3451.2 |  241.5 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 59.952 ms |  9.87 | 41 |  695.1 | 1199.0 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 64.428 ms | 10.61 | 41 |  646.8 | 1288.6 |    1272 B |        4.42 |
