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
Reader=String  

```
| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.036 ms |  1.00 | 20 | 9956.6 |   81.4 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.270 ms |  1.61 | 20 | 6199.1 |  130.8 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  2.774 ms |  1.36 | 20 | 7306.7 |  111.0 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  2.910 ms |  1.00 | 20 | 6966.6 |  116.4 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  5.305 ms |  1.82 | 20 | 3821.6 |  212.2 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  3.838 ms |  1.32 | 20 | 5282.4 |  153.5 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 17.574 ms |  1.00 | 20 | 1153.5 |  703.0 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  7.541 ms |  0.43 | 20 | 2688.4 |  301.6 |  51.31 KB |        8.77 |
| Sylvan___ | Floats | 25000 | 59.752 ms |  3.40 | 20 |  339.3 | 2390.1 |  18.61 KB |        3.18 |
| CsvHelper | Floats | 25000 | 27.468 ms |  1.56 | 20 |  738.0 | 1098.7 |   6.09 KB |        1.04 |
