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
| Sep______ | Row    | 25000 |  2.012 ms |  1.00 | 20 | 10101.4 |   80.5 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.154 ms |  1.57 | 20 |  6442.0 |  126.2 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.515 ms |  1.25 | 20 |  8079.4 |  100.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  2.845 ms |  1.00 | 20 |  7142.5 |  113.8 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.189 ms |  1.83 | 20 |  3915.7 |  207.6 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.499 ms |  1.23 | 20 |  5807.5 |  140.0 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 16.991 ms |  1.00 | 20 |  1195.9 |  679.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.565 ms |  0.45 | 20 |  2686.0 |  302.6 |  53.02 KB |        9.06 |
| Sylvan___ | Floats | 25000 | 62.710 ms |  3.69 | 20 |   324.0 | 2508.4 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 26.991 ms |  1.59 | 20 |   752.8 | 1079.6 |   6.09 KB |        1.04 |
