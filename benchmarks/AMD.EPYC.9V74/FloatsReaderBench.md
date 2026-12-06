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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.028 ms |  1.00 | 20 | 10019.1 |   81.1 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  2.913 ms |  1.44 | 20 |  6975.8 |  116.5 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.390 ms |  1.18 | 20 |  8501.8 |   95.6 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  2.658 ms |  1.00 | 20 |  7643.4 |  106.3 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.026 ms |  1.89 | 20 |  4042.8 |  201.0 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.305 ms |  1.24 | 20 |  6148.3 |  132.2 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 16.960 ms |  1.00 | 20 |  1198.1 |  678.4 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.551 ms |  0.45 | 20 |  2691.0 |  302.0 |  54.34 KB |        9.29 |
| Sylvan___ | Floats | 25000 | 61.884 ms |  3.65 | 20 |   328.4 | 2475.4 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 27.192 ms |  1.60 | 20 |   747.3 | 1087.7 |   6.09 KB |        1.04 |
