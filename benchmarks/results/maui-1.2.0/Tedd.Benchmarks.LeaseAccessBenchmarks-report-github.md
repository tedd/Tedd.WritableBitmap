```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.10251/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 5950X 3.40GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Net10  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

Job=Net10  IterationCount=10  IterationTime=250ms
LaunchCount=1  WarmupCount=3

```
| Method | Mean      | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|------- |----------:|----------:|----------:|------:|----------:|------------:|
| Before | 26.044 ns | 0.1707 ns | 0.1016 ns |  1.00 |         - |          NA |
| After  |  4.437 ns | 0.0393 ns | 0.0234 ns |  0.17 |         - |          NA |
