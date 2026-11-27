namespace Cistern.Tests;

using Cistern.SystemLinq;
using System;
using System.Collections.Generic;
using Xunit;

public class OperatorTests
{
    public enum Source { Array, List, Collection, Enumerable }

    private static IEnumerable<int> Create(Source source, int[] items) =>
        source switch
        {
            Source.Array => items,
            Source.List => new List<int>(items),
            Source.Collection => new LinkedList<int>(items),
            Source.Enumerable => new TrackingEnumerable<int>(items),
            _ => throw new ArgumentOutOfRangeException(nameof(source)),
        };

    private static List<T> Pull<T>(IEnumerable<T> source)
    {
        var items = new List<T>();
        foreach (var item in source)
            items.Add(item);
        return items;
    }

    private static T[] Push<T>(IEnumerable<T> source) => TestCollect<T>.Run(EnumerableNode.From(source), new Log());

    // each query against its expected result, pulled and pushed
    private static void Check<T>(IEnumerable<T> query, List<T> expected)
    {
        Assert.Equal(expected, Pull(query));
        Assert.Equal(expected, Push(query));
    }

    public static TheoryData<Source, int[]> Sources()
    {
        var data = new TheoryData<Source, int[]>();
        foreach (var source in Enum.GetValues<Source>())
        {
            data.Add(source, []);
            data.Add(source, [7]);
            data.Add(source, [5, 8, 1, 4, 4, 9, 2]);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Select(Source source, int[] items)
    {
        var expected = new List<string>();
        foreach (var x in items)
            expected.Add($"<{x}>");

        Check(Create(source, items).Select(x => $"<{x}>"), expected);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void SelectIndexed(Source source, int[] items)
    {
        var expected = new List<int>();
        for (var i = 0; i < items.Length; ++i)
            expected.Add(items[i] * 100 + i);

        Check(Create(source, items).Select((x, i) => x * 100 + i), expected);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Where(Source source, int[] items)
    {
        var expected = new List<int>();
        foreach (var x in items)
            if (x % 2 == 0)
                expected.Add(x);

        Check(Create(source, items).Where(x => x % 2 == 0), expected);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void WhereIndexed(Source source, int[] items)
    {
        var expected = new List<int>();
        for (var i = 0; i < items.Length; ++i)
            if ((items[i] + i) % 3 != 0)
                expected.Add(items[i]);

        Check(Create(source, items).Where((x, i) => (x + i) % 3 != 0), expected);
    }

    // an indexed operator counts what reaches it, not the original source
    [Theory]
    [MemberData(nameof(Sources))]
    public void Stacked(Source source, int[] items)
    {
        var expected = new List<int>();
        var whereIndex = 0;
        var selectIndex = 0;
        foreach (var x in items)
        {
            if (x > 1
                && (x + whereIndex++) % 2 == 0)
            {
                var y = x * 10 + selectIndex++;
                if (y % 3 != 0)
                    expected.Add(y + 1);
            }
        }

        // the counters are per run: each run's indices start again at 0
        IEnumerable<int> Query()
        {
            var whereCount = 0;
            var selectCount = 0;
            return Create(source, items)
                .Where(x => x > 1)
                .Where((x, i) => { Assert.Equal(whereCount++, i); return (x + i) % 2 == 0; })
                .Select((x, i) => { Assert.Equal(selectCount++, i); return x * 10 + i; })
                .Where(y => y % 3 != 0)
                .Select(y => y + 1);
        }

        Assert.Equal(expected, Pull(Query()));
        Assert.Equal(expected, Push(Query()));
    }

    public enum Operator { Select, SelectIndexed, Where, WhereIndexed }

    private static IEnumerable<int> Apply(Operator op, IEnumerable<int> source) =>
        op switch
        {
            Operator.Select => source.Select(x => x + 1),
            Operator.SelectIndexed => source.Select((x, i) => x + i + 1),
            Operator.Where => source.Where(x => true),
            Operator.WhereIndexed => source.Where((x, i) => true),
            _ => throw new ArgumentOutOfRangeException(nameof(op)),
        };

    // the items hold no 0 and the selectors add 1, so a default Current is not an element
    public static TheoryData<Source, Operator, int[]> SourcesAndOperators()
    {
        var data = new TheoryData<Source, Operator, int[]>();
        foreach (var source in Enum.GetValues<Source>())
            foreach (var op in Enum.GetValues<Operator>())
            {
                data.Add(source, op, []);
                data.Add(source, op, [7]);
                data.Add(source, op, [5, 8, 1, 4]);
            }
        return data;
    }

    [Theory]
    [MemberData(nameof(SourcesAndOperators))]
    public void Pull_AfterTheEnd_MoveNextIsFalseAndCurrentDefault(Source source, Operator op, int[] items)
    {
        using var enumerator = Apply(op, Create(source, items)).GetEnumerator();
        while (enumerator.MoveNext()) { }

        Assert.Equal(0, enumerator.Current);
        Assert.False(enumerator.MoveNext());
        Assert.Equal(0, enumerator.Current);
    }

    [Theory]
    [MemberData(nameof(SourcesAndOperators))]
    public void Pull_AfterDispose_MoveNextIsFalseAndCurrentDefault(Source source, Operator op, int[] items)
    {
        var enumerator = Apply(op, Create(source, items)).GetEnumerator();
        Assert.Equal(items.Length > 0, enumerator.MoveNext());

        enumerator.Dispose();

        Assert.False(enumerator.MoveNext());
        Assert.Equal(0, enumerator.Current);
        enumerator.Dispose();
    }

    [Fact]
    public void NullArguments()
    {
        IEnumerable<int> nullSource = null!;
        IEnumerable<int> source = [1];

        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Select(x => x)).ParamName);
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Select((x, i) => x)).ParamName);
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Where(x => true)).ParamName);
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Where((x, i) => true)).ParamName);

        Assert.Equal("selector", Assert.Throws<ArgumentNullException>(() => source.Select((Func<int, int>)null!)).ParamName);
        Assert.Equal("selector", Assert.Throws<ArgumentNullException>(() => source.Select((Func<int, int, int>)null!)).ParamName);
        Assert.Equal("predicate", Assert.Throws<ArgumentNullException>(() => source.Where((Func<int, bool>)null!)).ParamName);
        Assert.Equal("predicate", Assert.Throws<ArgumentNullException>(() => source.Where((Func<int, int, bool>)null!)).ParamName);

        // both null: source is reported
        Assert.Equal("source", Assert.Throws<ArgumentNullException>(() => nullSource.Select((Func<int, int>)null!)).ParamName);
    }

    [Fact]
    public void Deferred_NothingRunsUntilEnumerated()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);
        var calls = 0;

        var query = source.Where(x => { ++calls; return true; }).Select(x => { ++calls; return x; });
        using var enumerator = query.GetEnumerator();

        Assert.Equal(0, calls);
        Assert.Equal(0, source.GetEnumeratorCalls);
    }

    [Fact]
    public void Select_RunsTheSelectorOncePerElement()
    {
        var calls = 0;
        using var enumerator = new[] { 1, 2, 3 }.Select(x => { ++calls; return x; }).GetEnumerator();

        while (enumerator.MoveNext())
        {
            _ = enumerator.Current;
            _ = enumerator.Current;
        }

        Assert.Equal(3, calls);
    }

    [Fact]
    public void EachEnumerationRunsTheChainAgain()
    {
        var calls = 0;
        var query = new[] { 1, 2, 3 }.Select((x, i) => { ++calls; return x + i; });

        Assert.Equal([1, 3, 5], Pull(query));
        Assert.Equal([1, 3, 5], Pull(query));
        Assert.Equal([1, 3, 5], Push(query));
        Assert.Equal(9, calls);
    }

    [Fact]
    public void Push_StopsWhenTheChainAnswersFalse()
    {
        var seen = new List<int>();
        var query = new[] { 1, 2, 3, 4, 5, 6 }.Select(x => { seen.Add(x); return x; }).Where(x => x % 2 == 0);

        Assert.Equal([2, 4], TestCollect<int>.Run(EnumerableNode.From(query), new Log(), limit: 2));
        Assert.Equal([1, 2, 3, 4], seen);
    }

    [Fact]
    public void Pull_SelectorThrowing_SourceDisposedWithTheEnumerator()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);
        var enumerator = source.Select(x => x == 2 ? throw new TestException() : x).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Throws<TestException>(() => enumerator.MoveNext());
        enumerator.Dispose();

        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Push_PredicateThrowing_SourceAndChainDisposed()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);
        var log = new Log();
        var query = source.Where(x => x == 2 ? throw new TestException() : true);

        Assert.Throws<TestException>(() => TestCollect<int>.Run(EnumerableNode.From(query), log));

        Assert.Equal(1, source.Disposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void ResultIsACisternNode_NotAValueType()
    {
        var query = new[] { 1 }.Select(x => x).Where(x => true);

        Assert.False(query.GetType().IsValueType);
        Assert.False(query.GetEnumerator().GetType().IsValueType);
        Assert.True(query.GetType().IsAssignableTo(typeof(EnumerableNode<int>)));
    }
}
