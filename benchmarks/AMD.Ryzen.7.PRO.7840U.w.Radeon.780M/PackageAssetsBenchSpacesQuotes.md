```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9711)
AMD Ryzen 7 PRO 7840U w/ Radeon 780M Graphics 3.29GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.67 GB Total, 23.5 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean       | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |-----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |   9.553 ms |  1.00 | 41 | 4372.4 |  191.1 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  14.981 ms |  1.57 | 41 | 2788.1 |  299.6 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 |  20.322 ms |  2.13 | 41 | 2055.4 |  406.4 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 |  19.651 ms |  2.06 | 41 | 2125.6 |  393.0 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 |  86.802 ms |  9.09 | 41 |  481.2 | 1736.0 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 106.504 ms | 11.15 | 41 |  392.2 | 2130.1 |    1272 B |        4.42 |
