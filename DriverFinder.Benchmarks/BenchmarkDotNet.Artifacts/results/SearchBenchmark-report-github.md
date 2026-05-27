```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8457/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7535HS with Radeon Graphics 3.30GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 6.0.428
  [Host]     : .NET 6.0.36 (6.0.36, 6.0.3624.51421), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 6.0.36 (6.0.36, 6.0.3624.51421), X64 RyuJIT x86-64-v3


```
| Method        | Mean       | Error    | StdDev   |
|-------------- |-----------:|---------:|---------:|
| BruteForce    | 2,788.8 μs | 54.62 μs | 80.07 μs |
| PriorityQueue | 2,201.0 μs | 43.87 μs | 67.00 μs |
| Spatial       |   655.1 μs |  9.76 μs |  9.59 μs |
