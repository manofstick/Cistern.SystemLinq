using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class WhereMaths
{
    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public int HandcodedSum() =>
        _data switch
        {
            int[] array => SumLoop(array),
            List<int> list => SumLoop(CollectionsMarshal.AsSpan(list)),
            _ => SumLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Average")]
    public double HandcodedAverage() =>
        _data switch
        {
            int[] array => AverageLoop(array),
            List<int> list => AverageLoop(CollectionsMarshal.AsSpan(list)),
            _ => AverageLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Min")]
    public int HandcodedMin() =>
        _data switch
        {
            int[] array => MinLoop(array),
            List<int> list => MinLoop(CollectionsMarshal.AsSpan(list)),
            _ => MinLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Max")]
    public int HandcodedMax() =>
        _data switch
        {
            int[] array => MaxLoop(array),
            List<int> list => MaxLoop(CollectionsMarshal.AsSpan(list)),
            _ => MaxLoop(_data),
        };

    private static int SumLoop(ReadOnlySpan<int> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            sum = checked(sum + x);
        }
        return sum;
    }

    private static int SumLoop(IEnumerable<int> source)
    {
        var sum = 0;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            sum = checked(sum + x);
        }
        return sum;
    }

    private static double AverageLoop(ReadOnlySpan<int> source)
    {
        var sum = 0L;
        var count = 0L;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            sum = checked(sum + x);
            ++count;
        }
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements");
        return (double)sum / count;
    }

    private static double AverageLoop(IEnumerable<int> source)
    {
        var sum = 0L;
        var count = 0L;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            sum = checked(sum + x);
            ++count;
        }
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements");
        return (double)sum / count;
    }

    private static int MinLoop(ReadOnlySpan<int> source)
    {
        int result = default;
        var found = false;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            if (!found)
            {
                result = x;
                found = true;
            }
            else if (x < result)
            {
                result = x;
            }
        }
        if (!found)
            throw new InvalidOperationException("Sequence contains no elements");
        return result;
    }

    private static int MinLoop(IEnumerable<int> source)
    {
        int result = default;
        var found = false;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            if (!found)
            {
                result = x;
                found = true;
            }
            else if (x < result)
            {
                result = x;
            }
        }
        if (!found)
            throw new InvalidOperationException("Sequence contains no elements");
        return result;
    }

    private static int MaxLoop(ReadOnlySpan<int> source)
    {
        int result = default;
        var found = false;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            if (!found)
            {
                result = x;
                found = true;
            }
            else if (x > result)
            {
                result = x;
            }
        }
        if (!found)
            throw new InvalidOperationException("Sequence contains no elements");
        return result;
    }

    private static int MaxLoop(IEnumerable<int> source)
    {
        int result = default;
        var found = false;
        foreach (var x in source)
        {
            if ((x & 1) != 0)
                continue;
            if (!found)
            {
                result = x;
                found = true;
            }
            else if (x > result)
            {
                result = x;
            }
        }
        if (!found)
            throw new InvalidOperationException("Sequence contains no elements");
        return result;
    }
}
