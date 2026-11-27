using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cistern.Benchmarks;

// the loop a programmer would write for the container actually in hand
partial class SelectIdxDouble
{
    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public double HandcodedSum() =>
        _data switch
        {
            int[] array => SumLoop(array),
            List<int> list => SumLoop(CollectionsMarshal.AsSpan(list)),
            _ => SumLoop(_data),
        };

    private double SumLoop(ReadOnlySpan<int> source)
    {
        var sum = 0.0;
        var i = 0;
        foreach (var x in source)
        {
            sum += (x + i++) * 0.5;
        }
        return sum;
    }

    private double SumLoop(IEnumerable<int> source)
    {
        var sum = 0.0;
        var i = 0;
        foreach (var x in source)
        {
            sum += (x + i++) * 0.5;
        }
        return sum;
    }
}
