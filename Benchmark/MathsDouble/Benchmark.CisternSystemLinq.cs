using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class MathsDouble
{
    private IEnumerable<double> CisternQuery() =>
        _data;

    [Benchmark, BenchmarkCategory("Sum")]
    public double CisternSum() => CisternQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double CisternAverage() => CisternQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public double CisternMin() => CisternQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public double CisternMax() => CisternQuery().Max();
}
