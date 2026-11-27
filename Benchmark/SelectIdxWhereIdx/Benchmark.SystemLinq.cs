using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

partial class SelectIdxWhereIdx
{
    private IEnumerable<int> SystemLinqQuery() =>
        _data.Select(static (x, i) => (x + i) & 1023).Where(static (x, i) => ((x + i) & 1) == 0);

    [Benchmark, BenchmarkCategory("Sum")]
    public int SystemLinqSum() => SystemLinqQuery().Sum();

    [Benchmark, BenchmarkCategory("ToArray")]
    public int[] SystemLinqToArray() => SystemLinqQuery().ToArray();

    [Benchmark, BenchmarkCategory("ToList")]
    public List<int> SystemLinqToList() => SystemLinqQuery().ToList();

    [Benchmark, BenchmarkCategory("Foreach")]
    public int SystemLinqForeach()
    {
        var sum = 0;
        foreach (var x in SystemLinqQuery())
            sum += x;
        return sum;
    }
}
