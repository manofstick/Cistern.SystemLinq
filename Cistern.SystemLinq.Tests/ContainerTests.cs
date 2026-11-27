namespace Cistern.Tests;

using Cistern.SystemLinq;
using Cistern.SystemLinq.Chain;
using Cistern.SystemLinq.Containers;
using System;
using System.Collections.Generic;
using Xunit;

public class ContainerTests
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

    public static TheoryData<Source, int[]> Sources()
    {
        var data = new TheoryData<Source, int[]>();
        foreach (var source in Enum.GetValues<Source>())
        {
            data.Add(source, []);
            data.Add(source, [7]);
            data.Add(source, [1, 2, 3, 4, 5]);
        }
        return data;
    }

    [Fact]
    public void From_PicksTheContainerForTheSource()
    {
        Assert.IsType<ArrayNode<int>>(EnumerableNode.From<int>(new[] { 1 }));
        Assert.IsType<ListNode<int>>(EnumerableNode.From(new List<int> { 1 }));
        Assert.IsType<EnumeratorNode<int>>(EnumerableNode.From(new TrackingEnumerable<int>([1])));
        Assert.IsType<EnumeratorNode<int>>(EnumerableNode.From<int>(new LinkedList<int>([1])));
    }

    [Fact]
    public void From_UsesANodeAsItIs()
    {
        var node = EnumerableNode.From<int>([1, 2]);

        Assert.Same(node, EnumerableNode.From<int>(node));
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Pull_YieldsTheSource(Source source, int[] items)
    {
        Assert.Equal(items, Pull(EnumerableNode.From(Create(source, items))));
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Push_YieldsTheSource(Source source, int[] items)
    {
        var log = new Log();

        Assert.Equal(items, TestCollect<int>.Run(EnumerableNode.From(Create(source, items)), log));
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Push_StopsWhenTheChainAnswersFalse(Source source, int[] items)
    {
        var log = new Log();

        Assert.Equal(items[..Math.Min(2, items.Length)], TestCollect<int>.Run(EnumerableNode.From(Create(source, items)), log, limit: 2));
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Push_DisposesTheChainWhenItThrows(Source source, int[] items)
    {
        if (items.Length == 0)
            return;

        var log = new Log();

        Assert.Throws<TestException>(() => TestCollect<int>.Run(EnumerableNode.From(Create(source, items)), log, onItem: _ => throw new TestException()));
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Pull_AfterTheEnd_MoveNextIsFalseAndCurrentDefault(Source source, int[] items)
    {
        using var enumerator = EnumerableNode.From(Create(source, items)).GetEnumerator();
        while (enumerator.MoveNext()) { }

        Assert.Equal(default, enumerator.Current);
        Assert.False(enumerator.MoveNext());
        Assert.Equal(default, enumerator.Current);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Pull_AfterDispose_MoveNextIsFalseAndCurrentDefault(Source source, int[] items)
    {
        var enumerator = EnumerableNode.From(Create(source, items)).GetEnumerator();
        Assert.Equal(items.Length > 0, enumerator.MoveNext());

        enumerator.Dispose();

        Assert.False(enumerator.MoveNext());
        Assert.Equal(default, enumerator.Current);
        enumerator.Dispose();
    }

    [Fact]
    public void Pull_HostsAnArrayChainWithoutAState()
    {
        Assert.Equal(typeof(SimpleEnumerator<,>), HostOf(new[] { 1 }.Select(x => x).Where(x => true)));
        Assert.Equal(typeof(Enumerator<,>), HostOf(new List<int> { 1 }.Select(x => x)));
        Assert.Equal(typeof(Enumerator<,>), HostOf(new TrackingEnumerable<int>([1]).Select(x => x)));

        static Type HostOf<T>(IEnumerable<T> query) => query.GetEnumerator().GetType().GetGenericTypeDefinition();
    }

    [Fact]
    public void Array_CovariantArray()
    {
        IEnumerable<object> source = new[] { "a", "b" };

        Assert.IsType<ArrayNode<object>>(EnumerableNode.From(source));
        Assert.Equal(["a", "b"], Pull(EnumerableNode.From(source)));
        Assert.Equal(["a", "b"], TestCollect<object>.Run(EnumerableNode.From(source), new Log()));
    }

    [Fact]
    public void List_ChangedWhilePulledThrows()
    {
        var list = new List<int> { 1, 2, 3 };
        using var enumerator = EnumerableNode.From(list).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        list.Add(4);
        Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
    }

    [Fact]
    public void List_ChangedWhilePushedThrows()
    {
        var list = new List<int> { 1, 2, 3 };
        var log = new Log();

        Assert.Throws<InvalidOperationException>(() => TestCollect<int>.Run(EnumerableNode.From(list), log, onItem: list.Add));
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void List_ChangedBeforeTheFirstMoveNextIsSeen()
    {
        var list = new List<int> { 1, 2 };
        using var enumerator = EnumerableNode.From(list).GetEnumerator();

        list.Add(3);
        var items = new List<int>();
        while (enumerator.MoveNext())
            items.Add(enumerator.Current);

        Assert.Equal([1, 2, 3], items);
    }

    [Fact]
    public void Enumerable_PullOpensTheSourceOnTheFirstMoveNext()
    {
        var source = new TrackingEnumerable<int>([1, 2]);
        var enumerator = EnumerableNode.From(source).GetEnumerator();
        Assert.Equal(0, source.GetEnumeratorCalls);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, source.GetEnumeratorCalls);
        enumerator.Dispose();
    }

    // as System.Linq's iterators: a MoveNext that threw opening the source leaves it unopened, for the next to open
    [Fact]
    public void Enumerable_PullOpensTheSourceAgainAfterOpeningThrew()
    {
        var source = new TrackingEnumerable<int>([1, 2], failedOpens: 1);
        var enumerator = EnumerableNode.From(source).GetEnumerator();

        Assert.Throws<TestException>(() => enumerator.MoveNext());
        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, enumerator.Current);
        Assert.Equal(2, source.GetEnumeratorCalls);

        enumerator.Dispose();
        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PullDisposedUnmovedNeverOpensTheSource()
    {
        var source = new TrackingEnumerable<int>([1, 2]);

        EnumerableNode.From(source).GetEnumerator().Dispose();

        Assert.Equal(0, source.GetEnumeratorCalls);
    }

    [Fact]
    public void Enumerable_PullDisposesTheSourceOnceAtTheEnd()
    {
        var source = new TrackingEnumerable<int>([1, 2]);
        var enumerator = EnumerableNode.From(source).GetEnumerator();

        while (enumerator.MoveNext()) { }
        Assert.Equal(1, source.Disposed);

        enumerator.Dispose();
        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PullDisposesTheSourceOnEarlyDispose()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);
        var enumerator = EnumerableNode.From(source).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        enumerator.Dispose();

        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PullDisposesTheSourceAfterAThrow()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3], throwAt: 1);
        var enumerator = EnumerableNode.From(source).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Throws<TestException>(() => enumerator.MoveNext());
        enumerator.Dispose();

        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PushDisposesTheSource()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);

        TestCollect<int>.Run(EnumerableNode.From(source), new Log());

        Assert.Equal(1, source.GetEnumeratorCalls);
        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PushDisposesTheSourceOnEarlyStop()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);

        TestCollect<int>.Run(EnumerableNode.From(source), new Log(), limit: 1);

        Assert.Equal(1, source.Disposed);
    }

    [Fact]
    public void Enumerable_PushDisposesTheSourceWhenTheSourceThrows()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3], throwAt: 1);
        var log = new Log();

        Assert.Throws<TestException>(() => TestCollect<int>.Run(EnumerableNode.From(source), log));

        Assert.Equal(1, source.Disposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Fact]
    public void Enumerable_PushDisposesTheSourceWhenTheChainThrows()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);
        var log = new Log();

        Assert.Throws<TestException>(() => TestCollect<int>.Run(EnumerableNode.From(source), log, onItem: _ => throw new TestException()));

        Assert.Equal(1, source.Disposed);
        Assert.Equal(1, log.AggregatorDisposed);
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Containers_UnderAnOperator(Source source, int[] items)
    {
        var log = new Log();
        SystemLinq.EnumerableNode<int> node = new TestIdentity<int>(new TestIdentity<int>(EnumerableNode.From(Create(source, items)), log), log);

        Assert.Equal(items, Pull(node));
        Assert.Equal(items, TestCollect<int>.Run(node, log));
    }
}
