```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.10251/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 5950X 3.40GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Net10  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

Job=Net10  IterationCount=10  IterationTime=250ms
LaunchCount=1  WarmupCount=3

```
| Method | Alpha | Mean     | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------- |------ |---------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Before** | **-1**    | **4.643 ns** | **0.0450 ns** | **0.0268 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| After  | -1    | 3.573 ns | 0.0648 ns | 0.0429 ns |  0.77 |    0.01 |         - |          NA |
|        |       |          |           |           |       |         |           |             |
| **Before** | **128**   | **4.462 ns** | **0.1206 ns** | **0.0798 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| After  | 128   | 3.084 ns | 0.0274 ns | 0.0163 ns |  0.69 |    0.01 |         - |          NA |
|        |       |          |           |           |       |         |           |             |
| **Before** | **255**   | **1.752 ns** | **0.0958 ns** | **0.0634 ns** |  **1.00** |    **0.05** |         **-** |          **NA** |
| After  | 255   | 1.704 ns | 0.0667 ns | 0.0397 ns |  0.97 |    0.04 |         - |          NA |
