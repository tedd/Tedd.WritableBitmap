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
| **Before** | **2**           | **21.68 ns** | **0.174 ns** | **0.115 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | 2           | 17.32 ns | 0.224 ns | 0.148 ns |  0.80 |    0.01 |         - |          NA |
|        |             |          |          |          |       |         |           |             |
| **Before** | **3**           | **21.12 ns** | **0.231 ns** | **0.153 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | 3           | 18.78 ns | 2.179 ns | 1.441 ns |  0.89 |    0.07 |         - |          NA |
|        |             |          |          |          |       |         |           |             |
| **Before** | **8**           | **25.60 ns** | **2.149 ns** | **1.422 ns** |  **1.00** |    **0.07** |         **-** |          **NA** |
| After  | 8           | 23.15 ns | 1.585 ns | 1.048 ns |  0.91 |    0.06 |         - |          NA |
