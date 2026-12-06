```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
INTEL XEON PLATINUM 8573C 2.99GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.2 GB Available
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
| Sep_                       | Cols  | 50000 |  7.654 ms |  1.00 | 41 | 5444.8 |  153.1 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 12.330 ms |  1.61 | 41 | 3380.0 |  246.6 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.211 ms |  1.73 | 41 | 3154.6 |  264.2 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 15.001 ms |  1.96 | 41 | 2778.2 |  300.0 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 76.303 ms |  9.97 | 41 |  546.2 | 1526.1 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 79.262 ms | 10.36 | 41 |  525.8 | 1585.2 |    1272 B |        4.42 |
