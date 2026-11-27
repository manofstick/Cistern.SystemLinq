using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class SelectIdxWhereIdx
{
    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public int HandcodedSum() =>
        _data switch
        {
            int[] array => SumLoop(array),
            List<int> list => SumLoop(CollectionsMarshal.AsSpan(list)),
            _ => SumLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("ToArray")]
    public int[] HandcodedToArray() =>
        _data switch
        {
            int[] array => ToArrayLoop(array),
            List<int> list => ToArrayLoop(CollectionsMarshal.AsSpan(list)),
            _ => ToArrayLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("ToList")]
    public List<int> HandcodedToList() =>
        _data switch
        {
            int[] array => ToListLoop(array),
            List<int> list => ToListLoop(CollectionsMarshal.AsSpan(list)),
            _ => ToListLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Foreach")]
    public int HandcodedForeach() =>
        _data switch
        {
            int[] array => ForeachLoop(array),
            List<int> list => ForeachLoop(CollectionsMarshal.AsSpan(list)),
            _ => ForeachLoop(_data),
        };

    private int SumLoop(ReadOnlySpan<int> source)
    {
        var sum = 0;
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                sum = checked(sum + (y));
        }
        return sum;
    }

    private int SumLoop(IEnumerable<int> source)
    {
        var sum = 0;
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                sum = checked(sum + (y));
        }
        return sum;
    }

    private int[] ToArrayLoop(ReadOnlySpan<int> source)
    {
        var items = new List<int>();
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                items.Add(y);
        }
        return items.ToArray();
    }

    private int[] ToArrayLoop(IEnumerable<int> source)
    {
        var items = new List<int>();
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                items.Add(y);
        }
        return items.ToArray();
    }

    private List<int> ToListLoop(ReadOnlySpan<int> source)
    {
        var items = new List<int>();
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                items.Add(y);
        }
        return items;
    }

    private List<int> ToListLoop(IEnumerable<int> source)
    {
        var items = new List<int>();
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                items.Add(y);
        }
        return items;
    }

    private int ForeachLoop(ReadOnlySpan<int> source)
    {
        var sum = 0;
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                sum += y;
        }
        return sum;
    }

    private int ForeachLoop(IEnumerable<int> source)
    {
        var sum = 0;
        var i = 0;
        foreach (var x in source)
        {
            var y = (x + i) & 1023;
            if (((y + i++) & 1) == 0)
                sum += y;
        }
        return sum;
    }
}
