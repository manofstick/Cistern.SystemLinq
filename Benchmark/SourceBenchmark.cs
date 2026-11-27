using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Cistern.Benchmarks;

public interface ISourceBenchmark
{
    int Length { get; set; }

    ContainerTypes ContainerType { get; set; }

    void SetupData();
}

public abstract class SourceBenchmark<T> : ISourceBenchmark
{
    protected IEnumerable<T> _data = [];

    [ParamsSource(typeof(Lengths), nameof(Lengths.Values))]
    public int Length { get; set; }

    [ParamsSource(typeof(Containers), nameof(Containers.Values))]
    public ContainerTypes ContainerType { get; set; }

    [GlobalSetup]
    public void SetupData()
    {
        var data = Create(Length);

        _data = ContainerType switch
        {
            ContainerTypes.Array => data.ToArray(),
            ContainerTypes.List => data.ToList(),
            ContainerTypes.Enumerable => data,
            _ => throw new ArgumentOutOfRangeException(nameof(ContainerType)),
        };
    }

    // a fresh sequence of the given length, enumerated lazily
    protected abstract IEnumerable<T> Create(int length);
}

public abstract class SourceBenchmark : SourceBenchmark<int>
{
    protected override IEnumerable<int> Create(int length)
    {
        for (var i = 0; i < length; ++i)
            yield return (i * 31) % 1000;
    }
}

// the int sources' values scaled, so every one is fractional but zero
public abstract class DoubleSourceBenchmark : SourceBenchmark<double>
{
    protected override IEnumerable<double> Create(int length)
    {
        for (var i = 0; i < length; ++i)
            yield return ((i * 31) % 1000 - 500) * 0.37;
    }
}

// the int sources' values as strings, made once in setup so the enumerable source allocates nothing as it yields
public abstract class StringSourceBenchmark : SourceBenchmark<string>
{
    protected override IEnumerable<string> Create(int length)
    {
        var values = new string[length];
        for (var i = 0; i < length; ++i)
            values[i] = ((i * 31) % 1000).ToString(CultureInfo.InvariantCulture);

        return Yield(values);
    }

    private static IEnumerable<string> Yield(string[] values)
    {
        foreach (var value in values)
            yield return value;
    }
}
