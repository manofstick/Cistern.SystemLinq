using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class WhereMaths
{
    private IEnumerable<int> SystemLinqQuery() =>
        _data.Where(static x => (x & 1) == 0);

    [Benchmark, BenchmarkCategory("Sum")]
    public int SystemLinqSum() => SystemLinqQuery().Sum();

    [Benchmark, BenchmarkCategory("Average")]
    public double SystemLinqAverage() => SystemLinqQuery().Average();

    [Benchmark, BenchmarkCategory("Min")]
    public int SystemLinqMin() => SystemLinqQuery().Min();

    [Benchmark, BenchmarkCategory("Max")]
    public int SystemLinqMax() => SystemLinqQuery().Max();
}
