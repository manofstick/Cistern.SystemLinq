namespace Cistern.Tests;

using Cistern.SystemLinq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using Xunit;
using L = System.Linq.Enumerable;

// Sum, Average, Min and Max against System.Linq's: the result to the bit (a float's sign of zero, a decimal's scale), or
// the exception's type and message (but a final full stop), over every source, directly and under a Where, an indexed Where and a Select, at
// lengths around the vector widths
public class MathsTests
{
    public enum Source { Array, List, Collection, Enumerable }

    public enum Shape { Plain, Where, WhereIdx, Select }

    private static readonly int[] Lengths = [0, 1, 2, 3, 4, 5, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 127, 128, 129, 1000];

    private static IEnumerable<T> Create<T>(Source source, T[] items) =>
        source switch
        {
            Source.Array => (T[])items.Clone(),
            Source.List => new List<T>(items),
            Source.Collection => new LinkedList<T>(items),
            Source.Enumerable => Yield(items),
            _ => throw new ArgumentOutOfRangeException(nameof(source)),
        };

    private static IEnumerable<T> Yield<T>(T[] items)
    {
        foreach (var item in items)
            yield return item;
    }

    private static bool Keep<T>(T x) =>
        x is null
        || (x.GetHashCode() & 4) == 0;

    private static (IEnumerable<T> Cistern, IEnumerable<T> SystemLinq) Queries<T>(Source source, Shape shape, T[] items)
    {
        var cistern = Create(source, items);
        var systemLinq = Create(source, items);

        return
            shape switch
            {
                Shape.Plain => (cistern, systemLinq),
                Shape.Where => (cistern.Where(Keep), L.Where(systemLinq, Keep)),
                Shape.WhereIdx => (cistern.Where((x, i) => i % 3 != 1), L.Where(systemLinq, (x, i) => i % 3 != 1)),
                Shape.Select => (cistern.Select(x => x), L.Select(systemLinq, x => x)),
                _ => throw new ArgumentOutOfRangeException(nameof(shape)),
            };
    }

    private static string Outcome<T>(Func<T> run)
    {
        try
        {
            return
                run() switch
                {
                    null => "null",
                    float f => $"{f.ToString(CultureInfo.InvariantCulture)} ({BitConverter.SingleToInt32Bits(f):X8})",
                    double d => $"{d.ToString(CultureInfo.InvariantCulture)} ({BitConverter.DoubleToInt64Bits(d):X16})",
                    IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                    var x => x.ToString()!,
                };
        }
        catch (Exception e)
        {
            // System.Linq ends the message with a full stop on some paths and not on others
            return $"{e.GetType().Name}: {e.Message.TrimEnd('.')}";
        }
    }

    private sealed class Mismatches
    {
        private readonly List<string> _found = [];

        public void Check<TItem, TResult>(string name, TItem[] items, Func<IEnumerable<TItem>, TResult> cistern, Func<IEnumerable<TItem>, TResult> systemLinq)
        {
            foreach (var source in Enum.GetValues<Source>())
            {
                foreach (var shape in Enum.GetValues<Shape>())
                {
                    var (c, s) = Queries(source, shape, items);
                    var expected = Outcome(() => systemLinq(s));
                    var actual = Outcome(() => cistern(c));
                    if (expected != actual)
                        _found.Add($"{name} {typeof(TItem).Name}[{items.Length}] {source} {shape}: expected {expected}, was {actual}");
                }
            }
        }

        public void AssertNone() => Assert.True(_found.Count == 0, string.Join(Environment.NewLine, _found.GetRange(0, Math.Min(_found.Count, 40))));
    }

    // ---- data

    private static T[] Values<T>(int length, Func<int, T> value)
    {
        var items = new T[length];
        for (var i = 0; i < length; ++i)
            items[i] = value(i);
        return items;
    }

    private static T?[] WithNulls<T>(T[] items)
        where T : struct
    {
        var result = new T?[items.Length];
        for (var i = 0; i < items.Length; ++i)
            result[i] = i % 4 == 1 ? null : items[i];
        return result;
    }

    private static IEnumerable<(string Name, int[] Items)> Ints(int length)
    {
        yield return ("small", Values(length, i => (i * 31) % 1000 - 500));
        yield return ("large", Values(length, i => int.MaxValue / 3 * (i % 5 == 4 ? -1 : 1)));

        // overflows in a vector lane though no prefix of the sequence does: MaxValue, then -1, then 1 in the first lane
        var lane = new int[length];
        if (length > 0)
            lane[0] = int.MaxValue;
        if (length > 1)
            lane[1] = -1;
        if (length > Vector<int>.Count)
            lane[Vector<int>.Count] = 1;
        yield return ("lane", lane);
    }

    private static IEnumerable<(string Name, long[] Items)> Longs(int length)
    {
        yield return ("small", Values(length, i => (long)((i * 31) % 1000 - 500)));
        yield return ("large", Values(length, i => long.MaxValue / 3 * (i % 5 == 4 ? -1 : 1)));

        var lane = new long[length];
        if (length > 0)
            lane[0] = long.MaxValue;
        if (length > 1)
            lane[1] = -1;
        if (length > Vector<long>.Count)
            lane[Vector<long>.Count] = 1;
        yield return ("lane", lane);
    }

    private static IEnumerable<(string Name, T[] Items)> Floats<T>(int length)
        where T : struct, IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        T Of(double d) => T.CreateTruncating(d);

        yield return ("values", Values(length, i => Of(((i * 31) % 1000 - 500) * 0.37)));
        yield return ("nanMiddle", Values(length, i => i == length / 2 ? T.NaN : Of(((i * 31) % 1000 - 500) * 0.37)));
        yield return ("nanFirst", Values(length, i => i == 0 ? T.NaN : Of(((i * 31) % 1000 - 500) * 0.37)));
        yield return ("nanLast", Values(length, i => i == length - 1 ? T.NaN : Of(((i * 31) % 1000) * 0.37)));
        yield return ("allNaN", Values(length, i => T.NaN));
        yield return ("nanThenNegative", Values(length, i => i < length / 3 ? T.NaN : Of(-1 - i)));
        yield return ("infinities", Values(length, i => (i % 3) switch { 0 => T.PositiveInfinity, 1 => T.NegativeInfinity, _ => Of(i) }));
        yield return ("zerosPositiveFirst", Values(length, i => (i % 3) switch { 0 => T.Zero, 1 => T.NegativeZero, _ => Of(1 + i) }));
        yield return ("zerosNegativeFirst", Values(length, i => (i % 3) switch { 0 => T.NegativeZero, 1 => T.Zero, _ => Of(1 + i) }));
        yield return ("nonPositiveZerosPositiveFirst", Values(length, i => (i % 3) switch { 0 => T.Zero, 1 => T.NegativeZero, _ => Of(-1 - i) }));
        yield return ("nonPositiveZerosNegativeFirst", Values(length, i => (i % 3) switch { 0 => T.NegativeZero, 1 => T.Zero, _ => Of(-1 - i) }));
        yield return ("large", Values(length, i => T.MaxValue / Of(3) * Of(i % 5 == 4 ? -1 : 1)));
    }

    private static IEnumerable<(string Name, decimal[] Items)> Decimals(int length)
    {
        yield return ("values", Values(length, i => ((i * 31) % 1000 - 500) * 0.37m));

        // equal values of different scales, so the one kept shows in the result's digits
        yield return ("scales", Values(length, i => (i % 2) switch { 0 => 1.0m, _ => 1.00m }));
        yield return ("large", Values(length, i => decimal.MaxValue / 3 * (i % 5 == 4 ? -1 : 1)));
    }

    // ---- Sum and Average

    [Fact]
    public void Sum_AgreesWithSystemLinq()
    {
        var m = new Mismatches();
        foreach (var length in Lengths)
        {
            foreach (var (name, items) in Ints(length))
            {
                m.Check(name, items, x => x.Sum(), x => L.Sum(x));
                m.Check(name, WithNulls(items), x => x.Sum(), x => L.Sum(x));
            }
            foreach (var (name, items) in Longs(length))
            {
                m.Check(name, items, x => x.Sum(), x => L.Sum(x));
                m.Check(name, WithNulls(items), x => x.Sum(), x => L.Sum(x));
            }
            foreach (var (name, items) in Floats<float>(length))
            {
                m.Check(name, items, x => x.Sum(), x => L.Sum(x));
                m.Check(name, WithNulls(items), x => x.Sum(), x => L.Sum(x));
            }
            foreach (var (name, items) in Floats<double>(length))
            {
                m.Check(name, items, x => x.Sum(), x => L.Sum(x));
                m.Check(name, WithNulls(items), x => x.Sum(), x => L.Sum(x));
            }
            foreach (var (name, items) in Decimals(length))
            {
                m.Check(name, items, x => x.Sum(), x => L.Sum(x));
                m.Check(name, WithNulls(items), x => x.Sum(), x => L.Sum(x));
            }
        }
        m.AssertNone();
    }

    [Fact]
    public void Average_AgreesWithSystemLinq()
    {
        var m = new Mismatches();
        foreach (var length in Lengths)
        {
            foreach (var (name, items) in Ints(length))
            {
                m.Check(name, items, x => x.Average(), x => L.Average(x));
                m.Check(name, WithNulls(items), x => x.Average(), x => L.Average(x));
                m.Check(name, items, x => x.Average(y => y), x => L.Average(x, y => y));
                m.Check(name, items, x => x.Average(y => (int?)y), x => L.Average(x, y => (int?)y));
            }
            foreach (var (name, items) in Longs(length))
            {
                m.Check(name, items, x => x.Average(), x => L.Average(x));
                m.Check(name, WithNulls(items), x => x.Average(), x => L.Average(x));
                m.Check(name, items, x => x.Average(y => y), x => L.Average(x, y => y));
                m.Check(name, items, x => x.Average(y => (long?)y), x => L.Average(x, y => (long?)y));
            }
            foreach (var (name, items) in Floats<float>(length))
            {
                m.Check(name, items, x => x.Average(), x => L.Average(x));
                m.Check(name, WithNulls(items), x => x.Average(), x => L.Average(x));
                m.Check(name, items, x => x.Average(y => y), x => L.Average(x, y => y));
                m.Check(name, items, x => x.Average(y => (float?)y), x => L.Average(x, y => (float?)y));
            }
            foreach (var (name, items) in Floats<double>(length))
            {
                m.Check(name, items, x => x.Average(), x => L.Average(x));
                m.Check(name, WithNulls(items), x => x.Average(), x => L.Average(x));
                m.Check(name, items, x => x.Average(y => y), x => L.Average(x, y => y));
                m.Check(name, items, x => x.Average(y => (double?)y), x => L.Average(x, y => (double?)y));
            }
            foreach (var (name, items) in Decimals(length))
            {
                m.Check(name, items, x => x.Average(), x => L.Average(x));
                m.Check(name, WithNulls(items), x => x.Average(), x => L.Average(x));
                m.Check(name, items, x => x.Average(y => y), x => L.Average(x, y => y));
                m.Check(name, items, x => x.Average(y => (decimal?)y), x => L.Average(x, y => (decimal?)y));
            }
        }
        m.AssertNone();
    }

    // ---- Min and Max

    [Fact]
    public void MinMax_AgreesWithSystemLinq()
    {
        var m = new Mismatches();
        foreach (var length in Lengths)
        {
            foreach (var (name, items) in Ints(length))
            {
                m.Check(name, items, x => x.Min(), x => L.Min(x));
                m.Check(name, items, x => x.Max(), x => L.Max(x));
                m.Check(name, WithNulls(items), x => x.Min(), x => L.Min(x));
                m.Check(name, WithNulls(items), x => x.Max(), x => L.Max(x));
                m.Check(name, items, x => x.Min(y => y), x => L.Min(x, y => y));
                m.Check(name, items, x => x.Max(y => (int?)y), x => L.Max(x, y => (int?)y));
            }
            foreach (var (name, items) in Longs(length))
            {
                m.Check(name, items, x => x.Min(), x => L.Min(x));
                m.Check(name, items, x => x.Max(), x => L.Max(x));
                m.Check(name, WithNulls(items), x => x.Min(), x => L.Min(x));
                m.Check(name, WithNulls(items), x => x.Max(), x => L.Max(x));
                m.Check(name, items, x => x.Max(y => y), x => L.Max(x, y => y));
                m.Check(name, items, x => x.Min(y => (long?)y), x => L.Min(x, y => (long?)y));
            }
            foreach (var (name, items) in Floats<float>(length))
            {
                m.Check(name, items, x => x.Min(), x => L.Min(x));
                m.Check(name, items, x => x.Max(), x => L.Max(x));
                m.Check(name, WithNulls(items), x => x.Min(), x => L.Min(x));
                m.Check(name, WithNulls(items), x => x.Max(), x => L.Max(x));
                m.Check(name, items, x => x.Min(y => y), x => L.Min(x, y => y));
                m.Check(name, items, x => x.Max(y => (float?)y), x => L.Max(x, y => (float?)y));
            }
            foreach (var (name, items) in Floats<double>(length))
            {
                m.Check(name, items, x => x.Min(), x => L.Min(x));
                m.Check(name, items, x => x.Max(), x => L.Max(x));
                m.Check(name, WithNulls(items), x => x.Min(), x => L.Min(x));
                m.Check(name, WithNulls(items), x => x.Max(), x => L.Max(x));
                m.Check(name, items, x => x.Max(y => y), x => L.Max(x, y => y));
                m.Check(name, items, x => x.Min(y => (double?)y), x => L.Min(x, y => (double?)y));
            }
            foreach (var (name, items) in Decimals(length))
            {
                m.Check(name, items, x => x.Min(), x => L.Min(x));
                m.Check(name, items, x => x.Max(), x => L.Max(x));
                m.Check(name, WithNulls(items), x => x.Min(), x => L.Min(x));
                m.Check(name, WithNulls(items), x => x.Max(), x => L.Max(x));
                m.Check(name, items, x => x.Min(y => y), x => L.Min(x, y => y));
                m.Check(name, items, x => x.Max(y => (decimal?)y), x => L.Max(x, y => (decimal?)y));
            }
        }
        m.AssertNone();
    }

    [Fact]
    public void MinMax_Generic_AgreesWithSystemLinq()
    {
        var m = new Mismatches();
        var ignoreCase = StringComparer.OrdinalIgnoreCase;
        var reversed = Comparer<int>.Create((a, b) => b.CompareTo(a));
        foreach (var length in Lengths)
        {
            var strings = Values(length, i => i % 7 == 3 ? null : ((i * 31) % 1000).ToString(CultureInfo.InvariantCulture) + (i % 2 == 0 ? "a" : "A"));
            m.Check("strings", strings, x => x.Min(), x => L.Min(x));
            m.Check("strings", strings, x => x.Max(), x => L.Max(x));
            m.Check("strings", strings, x => x.Min(ignoreCase), x => L.Min(x, ignoreCase));
            m.Check("strings", strings, x => x.Max(ignoreCase), x => L.Max(x, ignoreCase));
            m.Check("strings", strings, x => x.Min(y => y?.Length), x => L.Min(x, y => y?.Length));
            m.Check("strings", strings, x => x.Max(y => y), x => L.Max(x, y => y));

            var nulls = Values<string?>(length, i => null);
            m.Check("nulls", nulls, x => x.Min(), x => L.Min(x));
            m.Check("nulls", nulls, x => x.Max(ignoreCase), x => L.Max(x, ignoreCase));

            foreach (var (name, items) in Ints(length))
            {
                m.Check(name, items, x => x.Min(reversed), x => L.Min(x, reversed));
                m.Check(name, items, x => x.Max(reversed), x => L.Max(x, reversed));
                m.Check(name, items, x => x.Min((IComparer<int>?)null), x => L.Min(x, (IComparer<int>?)null));
                m.Check(name, items, x => x.Max(y => (uint)y), x => L.Max(x, y => (uint)y));
            }
            foreach (var (name, items) in Floats<double>(length))
            {
                m.Check(name, items, x => x.Min((IComparer<double>?)null), x => L.Min(x, (IComparer<double>?)null));
                m.Check(name, items, x => x.Max((IComparer<double>?)null), x => L.Max(x, (IComparer<double>?)null));
            }
        }
        m.AssertNone();
    }

    // a Min over float ends the run at the first NaN, as System.Linq's does, so the selector stops there
    [Fact]
    public void Min_StopsAtTheFirstNaN()
    {
        var items = new[] { 1.0, 2.0, double.NaN, 3.0, 4.0 };
        var calls = 0;

        var result = new List<double>(items).Min(x => { ++calls; return x; });

        Assert.True(double.IsNaN(result));
        Assert.Equal(3, calls);
    }

    [Fact]
    public void MathsArgumentChecks()
    {
        IEnumerable<int> nullSource = null!;
        Func<int, int> nullSelector = null!;

        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Average()).ParamName);
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Min()).ParamName);
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Max(Comparer<int>.Default)).ParamName);
        Assert.Equal("selector", Assert.Throws<ArgumentNullException>(() => new[] { 1 }.Average(nullSelector)).ParamName);
        Assert.Equal("selector", Assert.Throws<ArgumentNullException>(() => new[] { 1 }.Min(nullSelector)).ParamName);
        Assert.Equal("selector", Assert.Throws<ArgumentNullException>(() => new[] { 1 }.Max<int, int>(nullSelector)).ParamName);
    }
}
