using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class MathsDouble
{
    private IEnumerable<double> SystemLinqQuery() =>
        _data;

    [Benchmark, BenchmarkCategory("Sum")]
    public double SystemLinqSum() => SystemLinqQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double SystemLinqAverage() => SystemLinqQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public double SystemLinqMin() => SystemLinqQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public double SystemLinqMax() => SystemLinqQuery().Max();
}
