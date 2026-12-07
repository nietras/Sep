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
Quotes=False  Reader=String  

```
| Method | Parser                                        | Scope | Rows  | Mean       | MB | MB/s   | ns/row | Allocated |
|------- |---------------------------------------------- |------ |------ |-----------:|---:|-------:|-------:|----------:|
| Sep_   | SepParserAvx512To256CmpOrMoveMaskTzcnt        | Row   | 50000 |   3.475 ms | 29 | 8396.5 |   69.5 |     288 B |
| Sep_   | SepParserAvx512To2x256To512CmpOrMoveMaskTzcnt | Row   | 50000 |   3.498 ms | 29 | 8341.3 |   70.0 |     288 B |
| Sep_   | SepParserAvx512PackCmpOrMoveMaskTzcnt         | Row   | 50000 |   3.569 ms | 29 | 8175.2 |   71.4 |     288 B |
| Sep_   | SepParserVector256NrwCmpExtMsbTzcnt           | Row   | 50000 |   3.637 ms | 29 | 8024.0 |   72.7 |     288 B |
| Sep_   | SepParserAvx2PackCmpOrMoveMaskTzcnt           | Row   | 50000 |   3.655 ms | 29 | 7983.2 |   73.1 |     288 B |
| Sep_   | SepParserSse2PackCmpOrMoveMaskTzcnt           | Row   | 50000 |   3.895 ms | 29 | 7491.1 |   77.9 |     288 B |
| Sep_   | SepParserVector128NrwCmpExtMsbTzcnt           | Row   | 50000 |   3.979 ms | 29 | 7334.0 |   79.6 |     288 B |
| Sep_   | SepParserAvx256To128CmpOrMoveMaskTzcnt        | Row   | 50000 |   3.988 ms | 29 | 7316.4 |   79.8 |     288 B |
| Sep_   | SepParserVector512NrwCmpExtMsbTzcnt           | Row   | 50000 |   4.136 ms | 29 | 7055.0 |   82.7 |     288 B |
| Sep_   | SepParserIndexOfAny                           | Row   | 50000 |  17.481 ms | 29 | 1669.3 |  349.6 |     288 B |
| Sep_   | SepParserVector64NrwCmpExtMsbTzcnt            | Row   | 50000 | 113.088 ms | 29 |  258.0 | 2261.8 |     288 B |
