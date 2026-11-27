using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class Maths
{
    private IEnumerable<int> CisternQuery() =>
        _data;

    [Benchmark, BenchmarkCategory("Sum")]
    public int CisternSum() => CisternQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double CisternAverage() => CisternQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public int CisternMin() => CisternQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public int CisternMax() => CisternQuery().Max();
}
