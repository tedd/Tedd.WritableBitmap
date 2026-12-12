```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.10251/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 5950X 3.40GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Net10  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

Job=Net10  IterationCount=10  IterationTime=250ms
LaunchCount=1  WarmupCount=3

```
| Method   | Count   | Mean         | Error       | StdDev     | Ratio | Allocated | Alloc Ratio |
|--------- |-------- |-------------:|------------:|-----------:|------:|----------:|------------:|
| **PerPixel** | **4096**    |    **15.344 μs** |   **0.2494 μs** |  **0.1650 μs** |  **1.00** |         **-** |          **NA** |
| Bulk     | 4096    |     1.164 μs |   0.0224 μs |  0.0148 μs |  0.08 |         - |          NA |
|          |         |              |             |            |       |           |             |
| **PerPixel** | **2073600** | **6,812.607 μs** | **121.1238 μs** | **63.3501 μs** |  **1.00** |         **-** |          **NA** |
| Bulk     | 2073600 |   599.873 μs |  13.8360 μs |  9.1516 μs |  0.09 |         - |          NA |
