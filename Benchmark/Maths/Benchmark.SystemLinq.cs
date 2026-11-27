using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class Maths
{
    private IEnumerable<int> SystemLinqQuery() =>
        _data;

    [Benchmark, BenchmarkCategory("Sum")]
    public int SystemLinqSum() => SystemLinqQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double SystemLinqAverage() => SystemLinqQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public int SystemLinqMin() => SystemLinqQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public int SystemLinqMax() => SystemLinqQuery().Max();
}
