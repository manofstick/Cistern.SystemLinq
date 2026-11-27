using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class MathsDouble
{
    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public double HandcodedSum() =>
        _data switch
        {
            double[] array => SumLoop(array),
            List<double> list => SumLoop(CollectionsMarshal.AsSpan(list)),
            _ => SumLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Average")]
    public double HandcodedAverage() =>
        _data switch
        {
            double[] array => AverageLoop(array),
            List<double> list => AverageLoop(CollectionsMarshal.AsSpan(list)),
            _ => AverageLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Min")]
    public double HandcodedMin() =>
        _data switch
        {
            double[] array => MinLoop(array),
            List<double> list => MinLoop(CollectionsMarshal.AsSpan(list)),
            _ => MinLoop(_data),
        };

    [Benchmark(Baseline = true), BenchmarkCategory("Max")]
    public double HandcodedMax() =>
        _data switch
        {
            double[] array => MaxLoop(array),
            List<double> list => MaxLoop(CollectionsMarshal.AsSpan(list)),
            _ => MaxLoop(_data),
        };

    private static double SumLoop(ReadOnlySpan<double> source)
    {
        var sum = 0.0;
        foreach (var x in source)
        {
            sum += x;
        }
        return sum;
    }

    private static double SumLoop(IEnumerable<double> source)
    {
        var sum = 0.0;
        foreach (var x in source)
        {
            sum += x;
        }
        return sum;
    }

    private static double AverageLoop(ReadOnlySpan<double> source)
    {
        var sum = 0.0;
        var count = 0L;
        foreach (var x in source)
        {
            sum += x;
            ++count;
        }
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements");
        return (double)sum / count;
    }

    private static double AverageLoop(IEnumerable<double> source)
    {
        var sum = 0.0;
        var count = 0L;
        foreach (var x in source)
        {
            sum += x;
            ++count;
        }
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements");
        return (double)sum / count;
    }

    private static double MinLoop(ReadOnlySpan<double> source)
    {
        double result = default;
        var found = false;
        foreach (var x in source)
        {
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

    private static double MinLoop(IEnumerable<double> source)
    {
        double result = default;
        var found = false;
        foreach (var x in source)
        {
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

    private static double MaxLoop(ReadOnlySpan<double> source)
    {
        double result = default;
        var found = false;
        foreach (var x in source)
        {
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

    private static double MaxLoop(IEnumerable<double> source)
    {
        double result = default;
        var found = false;
        foreach (var x in source)
        {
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
