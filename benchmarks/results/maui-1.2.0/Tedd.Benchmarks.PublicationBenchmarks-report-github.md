```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.10251/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 5950X 3.40GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Net10  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

Job=Net10  IterationCount=10  IterationTime=250ms
LaunchCount=1  WarmupCount=3

```
| Method | BufferCount | Mean     | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|------- |------------ |---------:|---------:|---------:|------:|--------:|----------:|------------:|
| **Before** | **2**           | **18.46 ns** | **0.258 ns** | **0.171 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | 2           | 16.52 ns | 0.351 ns | 0.209 ns |  0.90 |    0.01 |         - |          NA |
|        |             |          |          |          |       |         |           |             |
| **Before** | **3**           | **18.11 ns** | **0.151 ns** | **0.100 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | 3           | 16.49 ns | 0.071 ns | 0.037 ns |  0.91 |    0.01 |         - |          NA |
|        |             |          |          |          |       |         |           |             |
| **Before** | **8**           | **18.12 ns** | **0.221 ns** | **0.146 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | 8           | 25.16 ns | 8.915 ns | 5.897 ns |  1.39 |    0.31 |         - |          NA |
