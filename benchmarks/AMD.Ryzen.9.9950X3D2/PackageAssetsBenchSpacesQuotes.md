```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 54.23 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=True  Reader=String  

```
| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  3.121 ms |  1.00 | 41 | 13383.4 |   62.4 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  5.944 ms |  1.90 | 41 |  7027.3 |  118.9 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 |  7.094 ms |  2.27 | 41 |  5888.4 |  141.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 |  7.794 ms |  2.50 | 41 |  5359.1 |  155.9 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 36.908 ms | 11.83 | 41 |  1131.7 |  738.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 37.229 ms | 11.93 | 41 |  1122.0 |  744.6 |    1272 B |        4.42 |
