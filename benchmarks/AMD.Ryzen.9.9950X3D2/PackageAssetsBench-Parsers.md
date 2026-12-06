```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 37.98 GB Available
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  EnvironmentVariables=DOTNET_GCDynamicAdaptationMode=0  Runtime=.NET 11.0  
Toolchain=CsProjCore  InvocationCount=Default  IterationTime=350ms  
MaxIterationCount=15  MinIterationCount=5  WarmupCount=6  
Quotes=False  Reader=String  

```
| Method | Parser                                          | Scope | Rows  | Mean      | MB | MB/s    | ns/row | Allocated |
|------- |------------------------------------------------ |------ |------ |----------:|---:|--------:|-------:|----------:|
| Sep_   | SepParserAvx512To2x256To512CmpOrMoveMaskTzcnt   | Row   | 50000 |  1.082 ms | 29 | 26960.1 |   21.6 |     288 B |
| Sep_   | SepParserAvx512To256CmpOrMoveMaskTzcnt          | Row   | 50000 |  1.098 ms | 29 | 26564.7 |   22.0 |     288 B |
| Sep_   | SepParserAvx512PackCmpOrMoveMaskTzcnt           | Row   | 50000 |  1.102 ms | 29 | 26478.5 |   22.0 |     288 B |
| Sep_   | SepParserVector512NrwCmpExtMsbTzcnt             | Row   | 50000 |  1.277 ms | 29 | 22845.5 |   25.5 |     288 B |
| Sep_   | SepParserVector256NrwCmpExtMsbTzcnt             | Row   | 50000 |  1.307 ms | 29 | 22322.5 |   26.1 |     288 B |
| Sep_   | SepParserAvx2As4x128To256PackCmpOrMoveMaskTzcnt | Row   | 50000 |  1.309 ms | 29 | 22293.3 |   26.2 |     288 B |
| Sep_   | SepParserAvx2PackCmpOrMoveMaskTzcnt             | Row   | 50000 |  1.330 ms | 29 | 21945.7 |   26.6 |     288 B |
| Sep_   | SepParserSse2PackCmpOrMoveMaskTzcnt             | Row   | 50000 |  1.451 ms | 29 | 20117.3 |   29.0 |     288 B |
| Sep_   | SepParserAvx256To128CmpOrMoveMaskTzcnt          | Row   | 50000 |  1.494 ms | 29 | 19527.0 |   29.9 |     288 B |
| Sep_   | SepParserVector128NrwCmpExtMsbTzcnt             | Row   | 50000 |  1.571 ms | 29 | 18571.8 |   31.4 |     288 B |
| Sep_   | SepParserIndexOfAny                             | Row   | 50000 |  8.981 ms | 29 |  3249.3 |  179.6 |     288 B |
| Sep_   | SepParserVector64NrwCmpExtMsbTzcnt              | Row   | 50000 | 51.401 ms | 29 |   567.7 | 1028.0 |     288 B |
