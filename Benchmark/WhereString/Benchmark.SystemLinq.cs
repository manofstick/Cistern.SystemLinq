using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class WhereString
{
    private IEnumerable<string> SystemLinqQuery() =>
        _data.Where(static x => (x[0] & 1) == 0);

    [Benchmark, BenchmarkCategory("ToArray")]
    public string[] SystemLinqToArray() => SystemLinqQuery().ToArray();

    [Benchmark, BenchmarkCategory("ToList")]
    public List<string> SystemLinqToList() => SystemLinqQuery().ToList();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int SystemLinqForeach()
    {
        var sum = 0;
        foreach (var x in SystemLinqQuery())
            sum += x.Length;
        return sum;
    }

    [Benchmark, BenchmarkCategory("ForeachNone")]
    public int SystemLinqForeachNone()
    {
        var sum = 0;
        foreach (var x in _data.Where(static x => x.Length > 3))
            sum += x.Length;
        return sum;
    }

    [Benchmark, BenchmarkCategory("ForeachAll")]
    public int SystemLinqForeachAll()
    {
        var sum = 0;
        foreach (var x in _data.Where(static x => x.Length < 4))
            sum += x.Length;
        return sum;
    }
}
