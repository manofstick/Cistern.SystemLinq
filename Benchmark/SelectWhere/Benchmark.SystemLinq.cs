using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class SelectWhere
{
    private IEnumerable<int> SystemLinqQuery() =>
        _data.Select(static x => x * 3).Where(static x => (x & 1) == 0);

    [Benchmark, BenchmarkCategory("Sum")]
    public int SystemLinqSum() => SystemLinqQuery().Sum();

    [Benchmark, BenchmarkCategory("ToArray")]
    public int[] SystemLinqToArray() => SystemLinqQuery().ToArray();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int SystemLinqForeach()
    {
        var sum = 0;
        foreach (var x in SystemLinqQuery())
            sum += x;
        return sum;
    }
}
