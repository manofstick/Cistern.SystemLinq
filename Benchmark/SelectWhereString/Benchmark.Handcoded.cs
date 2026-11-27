using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class SelectWhereString
{
    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public int HandcodedSum() =>
        _data switch
        {
            string[] array => SumLoop(array),
            List<string> list => SumLoop(CollectionsMarshal.AsSpan(list)),
            _ => SumLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("ToArray")]
    public int[] HandcodedToArray() =>
        _data switch
        {
            string[] array => ToArrayLoop(array),
            List<string> list => ToArrayLoop(CollectionsMarshal.AsSpan(list)),
            _ => ToArrayLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("ToList")]
    public List<int> HandcodedToList() =>
        _data switch
        {
            string[] array => ToListLoop(array),
            List<string> list => ToListLoop(CollectionsMarshal.AsSpan(list)),
            _ => ToListLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Foreach")]
    public int HandcodedForeach() =>
        _data switch
        {
            string[] array => ForeachLoop(array),
            List<string> list => ForeachLoop(CollectionsMarshal.AsSpan(list)),
            _ => ForeachLoop(_data),
        };

    private int SumLoop(ReadOnlySpan<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                sum = checked(sum + y);
        }
        return sum;
    }

    private int SumLoop(IEnumerable<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                sum = checked(sum + y);
        }
        return sum;
    }

    private int[] ToArrayLoop(ReadOnlySpan<string> source)
    {
        var items = new List<int>();
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                items.Add(y);
        }
        return items.ToArray();
    }

    private int[] ToArrayLoop(IEnumerable<string> source)
    {
        var items = new List<int>();
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                items.Add(y);
        }
        return items.ToArray();
    }

    private List<int> ToListLoop(ReadOnlySpan<string> source)
    {
        var items = new List<int>();
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                items.Add(y);
        }
        return items;
    }

    private List<int> ToListLoop(IEnumerable<string> source)
    {
        var items = new List<int>();
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                items.Add(y);
        }
        return items;
    }

    private int ForeachLoop(ReadOnlySpan<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                sum += y;
        }
        return sum;
    }

    private int ForeachLoop(IEnumerable<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            var y = (int)x[0];
            if ((y & 1) == 0)
                sum += y;
        }
        return sum;
    }
}
