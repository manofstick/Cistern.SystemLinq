using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class WhereSelectString
{
    private IEnumerable<int> CisternQuery() =>
        _data.Where(static x => (x[0] & 1) == 0).Select(static x => x.Length);

    [Benchmark, BenchmarkCategory("Sum")]
    public int CisternSum() => CisternQuery().Sum();

    [Benchmark, BenchmarkCategory("ToArray")]
    public int[] CisternToArray() => CisternQuery().ToArray();

    [Benchmark, BenchmarkCategory("ToList")]
    public List<int> CisternToList() => CisternQuery().ToList();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int CisternForeach()
    {
        var sum = 0;
        foreach (var x in CisternQuery())
            sum += x;
        return sum;
    }
}
