using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class SelectIdxDouble
{
    private IEnumerable<double> SystemLinqQuery() =>
        _data.Select(static (x, i) => (x + i) * 0.5);

    [Benchmark, BenchmarkCategory("Sum")]
    public double SystemLinqSum() => SystemLinqQuery().Sum();
}
