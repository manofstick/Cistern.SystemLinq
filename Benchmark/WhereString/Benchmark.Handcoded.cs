using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class WhereString
{
    [Benchmark(Baseline = true), BenchmarkCategory("ToArray")]
    public string[] HandcodedToArray() =>
        _data switch
        {
            string[] array => ToArrayLoop(array),
            List<string> list => ToArrayLoop(CollectionsMarshal.AsSpan(list)),
            _ => ToArrayLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("ToList")]
    public List<string> HandcodedToList() =>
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

    private string[] ToArrayLoop(ReadOnlySpan<string> source)
    {
        var items = new List<string>();
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                items.Add(x);
        }
        return items.ToArray();
    }

    private string[] ToArrayLoop(IEnumerable<string> source)
    {
        var items = new List<string>();
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                items.Add(x);
        }
        return items.ToArray();
    }

    private List<string> ToListLoop(ReadOnlySpan<string> source)
    {
        var items = new List<string>();
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                items.Add(x);
        }
        return items;
    }

    private List<string> ToListLoop(IEnumerable<string> source)
    {
        var items = new List<string>();
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                items.Add(x);
        }
        return items;
    }

    private int ForeachLoop(ReadOnlySpan<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                sum += x.Length;
        }
        return sum;
    }

    private int ForeachLoop(IEnumerable<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if ((x[0] & 1) == 0)
                sum += x.Length;
        }
        return sum;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("ForeachNone")]
    public int HandcodedForeachNone() =>
        _data switch
        {
            string[] array => ForeachNoneLoop(array),
            List<string> list => ForeachNoneLoop(CollectionsMarshal.AsSpan(list)),
            _ => ForeachNoneLoop(_data),
        };

    private int ForeachNoneLoop(ReadOnlySpan<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if (x.Length > 3)
                sum += x.Length;
        }
        return sum;
    }

    private int ForeachNoneLoop(IEnumerable<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if (x.Length > 3)
                sum += x.Length;
        }
        return sum;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("ForeachAll")]
    public int HandcodedForeachAll() =>
        _data switch
        {
            string[] array => ForeachAllLoop(array),
            List<string> list => ForeachAllLoop(CollectionsMarshal.AsSpan(list)),
            _ => ForeachAllLoop(_data),
        };

    private int ForeachAllLoop(ReadOnlySpan<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if (x.Length < 4)
                sum += x.Length;
        }
        return sum;
    }

    private int ForeachAllLoop(IEnumerable<string> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if (x.Length < 4)
                sum += x.Length;
        }
        return sum;
    }
}
