```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.10251/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 5950X 3.40GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Net10  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

Job=Net10  IterationCount=10  IterationTime=250ms
LaunchCount=1  WarmupCount=3

```
| Method | Width | Mean        | Error       | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------- |------ |------------:|------------:|----------:|------:|--------:|----------:|------------:|
| **Before** | **256**   |    **211.2 μs** |    **45.34 μs** |  **29.99 μs** |  **1.02** |    **0.20** |     **136 B** |        **1.00** |
| After  | 256   |    113.7 μs |    27.10 μs |  17.93 μs |  0.55 |    0.11 |     136 B |        1.00 |
|        |       |             |             |           |       |         |           |             |
| **Before** | **1920**  | **11,245.3 μs** | **1,134.14 μs** | **750.17 μs** |  **1.00** |    **0.09** |     **137 B** |        **1.00** |
| After  | 1920  |  6,080.3 μs |   213.62 μs | 127.12 μs |  0.54 |    0.04 |     136 B |        0.99 |
