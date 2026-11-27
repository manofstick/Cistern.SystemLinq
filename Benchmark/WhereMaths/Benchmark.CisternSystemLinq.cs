using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class WhereMaths
{
    private IEnumerable<int> CisternQuery() =>
        _data.Where(static x => (x & 1) == 0);

    [Benchmark, BenchmarkCategory("Sum")]
    public int CisternSum() => CisternQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double CisternAverage() => CisternQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public int CisternMin() => CisternQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public int CisternMax() => CisternQuery().Max();
}
