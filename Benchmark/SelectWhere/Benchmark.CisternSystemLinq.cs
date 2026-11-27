using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class SelectWhere
{
    private IEnumerable<int> CisternQuery() =>
        _data.Select(static x => x * 3).Where(static x => (x & 1) == 0);

    [Benchmark, BenchmarkCategory("Sum")]
    public int CisternSum() => CisternQuery().Sum();

    [Benchmark, BenchmarkCategory("ToArray")]
    public int[] CisternToArray() => CisternQuery().ToArray();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int CisternForeach()
    {
        var sum = 0;
        foreach (var x in CisternQuery())
            sum += x;
        return sum;
    }
}
