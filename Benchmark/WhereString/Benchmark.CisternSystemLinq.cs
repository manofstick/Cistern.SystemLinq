using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using Cistern.SystemLinq;

namespace Cistern.Benchmarks;

partial class WhereString
{
    private IEnumerable<string> CisternQuery() =>
        _data.Where(static x => (x[0] & 1) == 0);

    [Benchmark, BenchmarkCategory("ToArray")]
    public string[] CisternToArray() => CisternQuery().ToArray();

    [Benchmark, BenchmarkCategory("ToList")]
    public List<string> CisternToList() => CisternQuery().ToList();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int CisternForeach()
    {
        var sum = 0;
        foreach (var x in CisternQuery())
            sum += x.Length;
        return sum;
    }

    [Benchmark, BenchmarkCategory("ForeachNone")]
    public int CisternForeachNone()
    {
        var sum = 0;
        foreach (var x in _data.Where(static x => x.Length > 3))
            sum += x.Length;
        return sum;
    }

    [Benchmark, BenchmarkCategory("ForeachAll")]
    public int CisternForeachAll()
    {
        var sum = 0;
        foreach (var x in _data.Where(static x => x.Length < 4))
            sum += x.Length;
        return sum;
    }
}
