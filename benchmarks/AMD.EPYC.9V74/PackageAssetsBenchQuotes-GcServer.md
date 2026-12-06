```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V74 3.69GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.61 GB Total, 12.29 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Server=True  
Runtime=.NET 11.0  Toolchain=CsProjCore  InvocationCount=Default  
IterationTime=350ms  MaxIterationCount=15  MinIterationCount=5  
WarmupCount=6  Quotes=True  Reader=String  

```
| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    29.74 ms |  1.00 |  33 | 1119.2 |  594.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.36 ms |  0.55 |  33 | 2034.3 |  327.2 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    49.38 ms |  1.67 |  33 |  674.0 |  987.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    32.60 ms |  1.10 |  33 | 1021.1 |  651.9 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   607.28 ms |  1.00 | 665 | 1096.4 |  607.3 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   334.55 ms |  0.55 | 665 | 1990.1 |  334.6 | 264.07 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 1,005.18 ms |  1.66 | 665 |  662.4 | 1005.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   648.99 ms |  1.07 | 665 | 1025.9 |  649.0 | 261.35 MB |        1.00 |
