using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class SelectIdxDouble
{
    private IEnumerable<double> CisternQuery() =>
        _data.Select(static (x, i) => (x + i) * 0.5);

    [Benchmark, BenchmarkCategory("Sum")]
    public double CisternSum() => CisternQuery().Sum();
}
