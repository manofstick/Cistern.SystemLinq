namespace Cistern.Tests;

using Cistern.SystemLinq;
using System;
using System.Collections;
using System.Collections.Generic;
using Xunit;

public class ChainCoreTests
{
    private static readonly int[] Items = [1, 2, 3, 4, 5];

    private static EnumerableNode<int> Chain(Log log, int depth, int[]? items = null, int throwAt = -1)
    {
        EnumerableNode<int> node = new TestSource<int>(items ?? Items, log, throwAt);
        for (var i = 0; i < depth; ++i)
            node = new TestIdentity<int>(node, log);
        return node;
    }

    private static List<int> Drain(IEnumerator<int> enumerator)
    {
        var items = new List<int>();
        while (enumerator.MoveNext())
            items.Add(enumerator.Current);
        return items;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    public void Pull_YieldsEveryElement_BuildingEachNodeOnce(int depth)
    {
        var log = new Log();
        using var enumerator = Chain(log, depth).GetEnumerator();

        Assert.Equal(Items, Drain(enumerator));
        Assert.Equal(depth + 1, log.CreateViaPull);
        Assert.Equal(0, log.CreateViaPush);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    public void Push_YieldsEveryElement_BuildingEachNodeOnce(int depth)
    {
        var log = new Log();

        Assert.Equal(Items, TestCollect<int>.Run(Chain(log, depth), log));
        Assert.Equal(depth + 1, log.CreateViaPush);
        Assert.Equal(0, log.CreateViaPull);
        Assert.Equal(1, log.SourceDisposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void Push_StopsWhenTheChainAnswersFalse()
    {
        var log = new Log();

        Assert.Equal([1, 2], TestCollect<int>.Run(Chain(log, 2), log, limit: 2));
        Assert.Equal(1, log.SourceDisposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void Push_ReleasesSourceAndChainWhenTheSourceThrows()
    {
        var log = new Log();

        Assert.Throws<TestException>(() => TestCollect<int>.Run(Chain(log, 2, throwAt: 3), log));
        Assert.Equal(1, log.SourceDisposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void Pull_EachEnumerationIsIndependent()
    {
        var log = new Log();
        var node = Chain(log, 2);

        using var first = node.GetEnumerator();
        using var second = node.GetEnumerator();
        Assert.NotSame(first, second);

        Assert.True(first.MoveNext());
        Assert.True(first.MoveNext());
        Assert.Equal(Items, Drain(second));
        Assert.Equal(2, first.Current);
        Assert.Equal([3, 4, 5], Drain(first));
    }

    [Fact]
    public void Pull_CurrentIsDefaultBeforeTheFirstElementAndAfterTheLast()
    {
        using var enumerator = Chain(new Log(), 1).GetEnumerator();

        Assert.Equal(0, enumerator.Current);
        Drain(enumerator);
        Assert.Equal(0, enumerator.Current);
    }

    [Fact]
    public void Pull_DisposesTheChainOnceWhenItEnds()
    {
        var log = new Log();
        var enumerator = Chain(log, 2).GetEnumerator();

        Drain(enumerator);
        Assert.Equal(1, log.SourceDisposed);

        Assert.False(enumerator.MoveNext());
        enumerator.Dispose();
        enumerator.Dispose();
        Assert.Equal(1, log.SourceDisposed);
    }

    [Fact]
    public void Pull_DisposeBeforeTheEndDisposesTheChainOnceAndEndsIt()
    {
        var log = new Log();
        var enumerator = Chain(log, 2).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        enumerator.Dispose();
        Assert.Equal(1, log.SourceDisposed);

        Assert.False(enumerator.MoveNext());
        enumerator.Dispose();
        Assert.Equal(1, log.SourceDisposed);
    }

    [Fact]
    public void Pull_DisposeAfterAThrowDisposesTheChain()
    {
        var log = new Log();
        var enumerator = Chain(log, 2, throwAt: 2).GetEnumerator();

        Assert.Throws<TestException>(() => Drain(enumerator));
        Assert.Equal(0, log.SourceDisposed);
        enumerator.Dispose();
        Assert.Equal(1, log.SourceDisposed);
    }

    [Fact]
    public void Pull_EmptySource()
    {
        var log = new Log();
        using var enumerator = Chain(log, 2, items: []).GetEnumerator();

        Assert.False(enumerator.MoveNext());
        Assert.Equal(1, log.SourceDisposed);
    }

    [Fact]
    public void Pull_ResetThrows()
    {
        using var enumerator = Chain(new Log(), 1).GetEnumerator();

        Assert.Throws<NotSupportedException>(enumerator.Reset);
    }

    [Fact]
    public void Pull_NonGenericEnumerable()
    {
        var items = new List<object?>();
        foreach (var item in (IEnumerable)Chain(new Log(), 1))
            items.Add(item);

        Assert.Equal([1, 2, 3, 4, 5], items);
    }

    [Fact]
    public void Pull_ForeachOverTheNode()
    {
        var log = new Log();
        var items = new List<int>();
        foreach (var item in Chain(log, 3))
            items.Add(item);

        Assert.Equal(Items, items);
        Assert.Equal(1, log.SourceDisposed);
    }
}
