namespace Cistern.Tests;

using Cistern.SystemLinq;
using Cistern.SystemLinq.Aggregation;
using System;
using System.Collections.Generic;
using Xunit;

public class AggregationTests
{
    public enum Source { Array, List, Collection, Enumerable }

    private static IEnumerable<T> Create<T>(Source source, T[] items) =>
        source switch
        {
            Source.Array => items,
            Source.List => new List<T>(items),
            Source.Collection => new LinkedList<T>(items),
            Source.Enumerable => new TrackingEnumerable<T>(items),
            _ => throw new ArgumentOutOfRangeException(nameof(source)),
        };

    public static TheoryData<Source, int> SourcesAndLengths()
    {
        var data = new TheoryData<Source, int>();
        foreach (var source in Enum.GetValues<Source>())
            foreach (var length in new[] { 0, 1, 3, 4, 5, 8, 9, 1000 })
                data.Add(source, length);
        return data;
    }

    private static int[] Items(int length)
    {
        var items = new int[length];
        for (var i = 0; i < length; ++i)
            items[i] = (i * 31) % 1000;
        return items;
    }

    // ---- ToArray

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToArray_CopiesTheSource(Source source, int length)
    {
        var items = Items(length);
        var result = Create(source, items).ToArray();

        Assert.Equal(items, result);
        Assert.NotSame(items, result);
    }

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToArray_OfAChain(Source source, int length)
    {
        var items = Items(length);
        var expected = new List<int>();
        for (var i = 0; i < items.Length; ++i)
            if ((items[i] + i) % 2 == 0)
                expected.Add(items[i] * 3);

        Assert.Equal(expected, Create(source, items).Where((x, i) => (x + i) % 2 == 0).Select(x => x * 3).ToArray());
    }

    [Theory]
    [InlineData(Source.Array)]
    [InlineData(Source.List)]
    [InlineData(Source.Enumerable)]
    public void ToArray_EmptyIsTheSharedEmptyArray(Source source)
    {
        Assert.Same(Array.Empty<int>(), Create<int>(source, []).ToArray());
        Assert.Same(Array.Empty<int>(), Create(source, new[] { 1, 2 }).Where(x => false).ToArray());
    }

    [Fact]
    public void ToArray_EachCallIsANewArray()
    {
        var query = new[] { 1, 2, 3 }.Select(x => x);

        Assert.NotSame(query.ToArray(), query.ToArray());
    }

    [Fact]
    public void ToArray_ReferenceElements()
    {
        string?[] items = ["a", null, "c"];

        Assert.Equal<IEnumerable<string?>>(items, items.Select(x => x).ToArray());
    }

    [Fact]
    public void TryGetSize_OnlyWhereTheCountIsCertain()
    {
        int[] items = [1, 2, 3];

        static int? Size(IEnumerable<int> query) => ((EnumerableNode<int>)query).TryGetSize(out var size) ? size : null;

        Assert.Equal(3, Size(items.Select(x => x)));
        Assert.Equal(3, Size(new List<int>(items).Select(x => x)));
        Assert.Equal(3, Size(items.Select((x, i) => x + i).Select(x => x)));
        Assert.Null(Size(items.Where(x => true)));
        Assert.Null(Size(items.Where((x, i) => true)));
        Assert.Null(Size(items.Where(x => true).Select(x => x)));
        Assert.Null(Size(new LinkedList<int>(items).Select(x => x)));
        Assert.Null(Size(new TrackingEnumerable<int>(items).Select(x => x)));
    }

    [Fact]
    public void TryGetSpanAndFilter_ContainersAndAWhereOverOne()
    {
        int[] items = [1, 2, 3];
        Func<int, bool> predicate = x => true;

        // null where the node declines; otherwise whether it gave a filter, and that it is the Where's own
        static bool? Answer(IEnumerable<int> query, Delegate? expected = null)
        {
            if (!((EnumerableNode<int>)query).TryGetSpanAndFilter(out _, out var filter))
                return null;
            Assert.Same(expected, filter);
            return filter is not null;
        }

        Assert.False(Answer(EnumerableNode.From(items)));
        Assert.False(Answer(EnumerableNode.From(new List<int>(items))));
        Assert.True(Answer(items.Where(predicate), predicate));
        Assert.True(Answer(new List<int>(items).Where(predicate), predicate));
        Assert.Null(Answer(EnumerableNode.From(new LinkedList<int>(items))));
        Assert.Null(Answer(EnumerableNode.From(new TrackingEnumerable<int>(items))));
        Assert.Null(Answer(items.Select(x => x)));
        Assert.Null(Answer(items.Select((x, i) => x)));
        Func<int, int, bool> indexed = (x, i) => true;
        Assert.True(Answer(items.Where(indexed), indexed));
        Assert.Null(Answer(items.Where((x, i) => true).Where(x => true)));
        Assert.Null(Answer(items.Where(x => true).Where((x, i) => true)));
        Assert.Null(Answer(items.Where(x => true).Where(x => true)));
        Assert.Null(Answer(new LinkedList<int>(items).Where(x => true)));
    }

    [Fact]
    public void TryTo_OnlyANodeDirectlyOverASpan()
    {
        int[] items = [1, 2, 3];

        static bool Answers(IEnumerable<int> query) => ((EnumerableNode<int>)query).TryTo(SpanAllocators.Array, null, out _);

        Assert.True(Answers(EnumerableNode.From(items)));
        Assert.True(Answers(new List<int>(items).Select(x => x)));
        Assert.True(Answers(items.Select((x, i) => x)));
        Assert.True(Answers(items.Where(x => true)));
        Assert.True(Answers(items.Where((x, i) => true)));
        Assert.True(Answers(items.Select(x => x).Where(x => true)));
        Assert.True(Answers(items.Select((x, i) => x).Where(x => true)));
        Assert.True(Answers(items.Where(x => true).Where(x => true)));
        Assert.True(Answers(items.Where(x => true).Where(x => true).Where(x => true)));
        Assert.False(Answers(items.Where(x => true).Where(x => true).Where(x => true).Where(x => true)));
        Assert.True(Answers(items.Select(x => x).Where((x, i) => true)));
        Assert.True(Answers(items.Select((x, i) => x).Where((x, i) => true)));
        Assert.True(Answers(items.Where((x, i) => true).Select(x => x)));
        Assert.True(Answers(items.Where((x, i) => true).Select(x => x).Where(x => true)));
        Assert.False(Answers(items.Where((x, i) => true).Select((x, i) => x)));
        Assert.False(Answers(items.Where((x, i) => true).Select(x => x).Where((x, i) => true)));
        Assert.False(Answers(items.Where(x => true).Select(x => x).Where((x, i) => true)));
        Assert.False(Answers(items.Select(x => x).Where(x => true).Where((x, i) => true)));
        Assert.False(Answers(items.Select(x => x).Where((x, i) => true).Where(x => true).Where(x => true)));
        Assert.False(Answers(items.Where((x, i) => true).Where((x, i) => true)));
        Assert.False(Answers(items.Select(x => x).Where(x => true).Where(x => true)));
        Assert.False(Answers(items.Select(x => x).Select(x => x)));
        Assert.True(Answers(items.Where(x => true).Select(x => x)));
        Assert.True(Answers(new List<int>(items).Where(x => true).Select(x => x)));
        Assert.True(Answers(items.Where(x => true).Select(x => x).Where(x => true)));
        Assert.False(Answers(items.Where(x => true).Select((x, i) => x)));
        Assert.False(Answers(items.Where(x => true).Where((x, i) => true)));
        Assert.True(Answers(items.Where((x, i) => true).Where(x => true)));
        Assert.True(Answers(items.Where((x, i) => true).Where(x => true).Where(x => true)));
        Assert.False(Answers(items.Where((x, i) => true).Where(x => true).Where(x => true).Where(x => true)));
        Assert.False(Answers(items.Where(x => true).Where(x => true).Select(x => x)));
        Assert.False(Answers(items.Where(x => true).Select(x => x).Where(x => true).Where(x => true)));
        Assert.False(Answers(new LinkedList<int>(items).Select(x => x)));
    }

    // lengths either side of a 32-element mask and of the masks kept on the stack (8192 elements)
    // every shape with an indexed operator that runs over a span gives the push's elements, and runs the user code as
    // often, in the same order and with the same indexes, as the push over an enumerable of the same items
    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArrayToList_IndexedAgreesWithThePush(Source source, int length)
    {
        var items = Items(length);
        var shapes = new Func<IEnumerable<int>, List<string>, IEnumerable<int>>[]
        {
            (q, log) => q.Select((x, i) => { log.Add($"s{x},{i}"); return x * 3 + i; }).Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }),
            (q, log) => q.Select(x => { log.Add($"s{x}"); return x * 3; }).Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) % 3) != 0; }),
            (q, log) => q.Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }).Select(x => { log.Add($"s{x}"); return x * 3; }),
            (q, log) => q.Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }).Select(x => { log.Add($"s{x}"); return x * 3; }).Where(x => { log.Add($"f{x}"); return x % 5 != 0; }),
            (q, log) => q.Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }).Where(x => { log.Add($"v{x}"); return x % 3 != 0; }).Where(x => { log.Add($"f{x}"); return x % 5 != 0; }),
            (q, log) => q.Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }).Select((x, i) => { log.Add($"s{x},{i}"); return x + i; }),
            (q, log) => q.Where(x => { log.Add($"v{x}"); return x % 3 != 0; }).Select(x => { log.Add($"s{x}"); return x * 3; }).Where((x, i) => { log.Add($"w{x},{i}"); return ((x + i) & 1) == 0; }),
        };

        foreach (var shape in shapes)
        {
            var expectedLog = new List<string>();
            var expected = shape(Create(Source.Enumerable, items), expectedLog).ToArray();

            var log = new List<string>();
            Assert.Equal(expected, shape(Create(source, items), log).ToArray());
            Assert.Equal(expectedLog, log);

            log.Clear();
            Assert.Equal(expected, shape(Create(source, items), log).ToList());
            Assert.Equal(expectedLog, log);
        }
    }

    public static TheoryData<Source, int> SourcesAndMaskLengths()
    {
        var data = new TheoryData<Source, int>();
        foreach (var source in Enum.GetValues<Source>())
            foreach (var length in new[] { 0, 1, 31, 32, 33, 64, 65, 1000, 8192, 8193, 10000 })
                data.Add(source, length);
        return data;
    }

    // a filter reading the index is run through the indexed Where alone
    private static readonly (string Name, Func<int, int, bool> Keep)[] Filters =
    [
        ("all", (x, i) => true),
        ("none", (x, i) => false),
        ("alternate", (x, i) => i % 2 == 0),
        ("whole masks", (x, i) => (i / 32) % 2 == 0),
        ("sparse", (x, i) => i % 97 == 5),
        ("by value", (x, i) => x % 3 == 0),
    ];

    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArray_Where(Source source, int length)
    {
        var items = Items(length);
        foreach (var (name, keep) in Filters)
        {
            var expected = new List<int>();
            for (var i = 0; i < items.Length; ++i)
                if (keep(items[i], i))
                    expected.Add(items[i]);

            Assert.Equal(expected, Create(source, items).Where((x, i) => keep(x, i)).ToArray());

            if (name is "all" or "none" or "by value")
                Assert.Equal(expected, Create(source, items).Where(x => keep(x, -1)).ToArray());
        }
    }

    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArray_Select(Source source, int length)
    {
        var items = Items(length);
        var expected = new int[items.Length];
        var expectedIndexed = new int[items.Length];
        for (var i = 0; i < items.Length; ++i)
        {
            expected[i] = items[i] * 3;
            expectedIndexed[i] = items[i] * 3 + i;
        }

        Assert.Equal(expected, Create(source, items).Select(x => x * 3).ToArray());
        Assert.Equal(expectedIndexed, Create(source, items).Select((x, i) => x * 3 + i).ToArray());
    }

    // the user code runs once per element, in order, with the element's index, however the node answers
    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToArray_RunsUserCodeOncePerElementInOrder(Source source, int length)
    {
        var items = Items(length);
        var expected = new List<(int, int)>();
        for (var i = 0; i < items.Length; ++i)
            expected.Add((items[i], i));

        var calls = new List<(int, int)>();
        Create(source, items).Select((x, i) => { calls.Add((x, i)); return x; }).ToArray();
        Assert.Equal(expected, calls);

        calls.Clear();
        Create(source, items).Where((x, i) => { calls.Add((x, i)); return i % 2 == 0; }).ToArray();
        Assert.Equal(expected, calls);

        var seen = new List<int>();
        Create(source, items).Select(x => { seen.Add(x); return x; }).ToArray();
        Assert.Equal(items, seen);

        seen.Clear();
        Create(source, items).Where(x => { seen.Add(x); return true; }).ToArray();
        Assert.Equal(items, seen);
    }

    [Theory]
    [InlineData(Source.Array)]
    [InlineData(Source.List)]
    public void ToArray_EmptyOverASpanIsTheSharedEmptyArray(Source source)
    {
        Assert.Same(Array.Empty<int>(), Create<int>(source, []).Select(x => x).ToArray());
        Assert.Same(Array.Empty<int>(), Create<int>(source, []).Select((x, i) => x).ToArray());
        Assert.Same(Array.Empty<int>(), Create<int>(source, []).Where(x => true).ToArray());
        Assert.Same(Array.Empty<int>(), Create(source, new[] { 1, 2 }).Where((x, i) => false).ToArray());
    }

    [Fact]
    public void ToArray_UserCodeThrowingOverASpanPropagates()
    {
        var items = Items(10000);

        Assert.Throws<TestException>(() => items.Select((x, i) => i == 5000 ? throw new TestException() : x).ToArray());
        Assert.Throws<TestException>(() => items.Where((x, i) => i == 9000 ? throw new TestException() : true).ToArray());
        Assert.Throws<TestException>(() => items.Select(x => x).Where(x => x == items[9000] ? throw new TestException() : true).ToArray());
    }

    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArray_SelectWhere(Source source, int length)
    {
        var items = Items(length);
        foreach (var (name, keep) in Filters)
        {
            if (name is not ("all" or "none" or "by value"))
                continue;

            var expected = new List<int>();
            var expectedIndexed = new List<int>();
            for (var i = 0; i < items.Length; ++i)
            {
                if (keep(items[i] * 3, -1))
                    expected.Add(items[i] * 3);
                if (keep(items[i] * 3 + i, -1))
                    expectedIndexed.Add(items[i] * 3 + i);
            }

            Assert.Equal(expected, Create(source, items).Select(x => x * 3).Where(x => keep(x, -1)).ToArray());
            Assert.Equal(expectedIndexed, Create(source, items).Select((x, i) => x * 3 + i).Where(x => keep(x, -1)).ToArray());
        }
    }

    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArray_WhereSelect(Source source, int length)
    {
        var items = Items(length);
        foreach (var (name, keep) in Filters)
        {
            if (name is not ("all" or "none" or "by value"))
                continue;

            var expected = new List<int>();
            var expectedThenFiltered = new List<int>();
            var expectedIndexed = new List<int>();
            var n = 0;
            foreach (var item in items)
            {
                if (!keep(item, -1))
                    continue;
                expected.Add(item * 3);
                if ((item * 3) % 2 == 0)
                    expectedThenFiltered.Add(item * 3);
                expectedIndexed.Add(item * 3 + n++);
            }

            Assert.Equal(expected, Create(source, items).Where(x => keep(x, -1)).Select(x => x * 3).ToArray());
            Assert.Equal(expectedThenFiltered, Create(source, items).Where(x => keep(x, -1)).Select(x => x * 3).Where(x => x % 2 == 0).ToArray());
            Assert.Equal(expectedIndexed, Create(source, items).Where(x => keep(x, -1)).Select((x, i) => x * 3 + i).ToArray());
            Assert.Equal(expectedIndexed.Select((x, i) => x - i).Where((x, i) => i % 2 == 0).ToArray(),
                Create(source, items).Where(x => keep(x, -1)).Select(x => x * 3).Where((x, i) => i % 2 == 0).ToArray());
        }
    }

    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToArray_WhereWhere(Source source, int length)
    {
        var items = Items(length);
        var expected = new List<int>();
        foreach (var item in items)
            if (item % 2 == 0
                && item % 3 == 0)
                expected.Add(item);

        Assert.Equal(expected, Create(source, items).Where(x => x % 2 == 0).Where(x => x % 3 == 0).ToArray());
        Assert.Equal(expected, Create(source, items).Where(x => x % 2 == 0).Where(x => true).Where(x => x % 3 == 0).ToArray());
        Assert.Equal(expected, Create(source, items).Where(x => x % 2 == 0).Where(x => x % 3 == 0).Where(x => true).Where(x => true).ToArray());
        Assert.Equal(expected, Create(source, items).Select(x => x).Where(x => x % 2 == 0).Where(x => x % 3 == 0).ToArray());
        Assert.Equal(expected, Create(source, items).Where((x, i) => x % 2 == 0).Where(x => x % 3 == 0).ToArray());

        // the index is the span's, and the filter from above runs where the indexed predicate holds
        var indexed = new List<int>();
        for (var i = 0; i < items.Length; ++i)
            if ((items[i] + i) % 3 != 0
                && items[i] % 2 == 0)
                indexed.Add(items[i]);
        var tested = new List<int>();
        Assert.Equal(indexed, Create(source, items).Where((x, i) => (x + i) % 3 != 0).Where(x => { tested.Add(x); return x % 2 == 0; }).ToArray());
        Assert.Equal(items.Where((x, i) => (x + i) % 3 != 0), tested);
    }

    // the selector and the filter alternate element by element, and a second filter runs only where the first held,
    // as the push runs them
    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToArray_FilteredUserCodeInPushOrder(Source source, int length)
    {
        var items = Items(length);

        var expected = new List<string>();
        var calls = new List<string>();
        foreach (var item in items)
        {
            expected.Add($"s{item}");
            expected.Add($"w{item * 3}");
        }
        Create(source, items).Select(x => { calls.Add($"s{x}"); return x * 3; }).Where(x => { calls.Add($"w{x}"); return x % 2 == 0; }).ToArray();
        Assert.Equal(expected, calls);

        expected.Clear();
        calls.Clear();
        foreach (var item in items)
        {
            expected.Add($"a{item}");
            if (item % 2 == 0)
                expected.Add($"b{item}");
        }
        Create(source, items).Where(x => { calls.Add($"a{x}"); return x % 2 == 0; }).Where(x => { calls.Add($"b{x}"); return true; }).ToArray();
        Assert.Equal(expected, calls);

        expected.Clear();
        calls.Clear();
        foreach (var item in items)
        {
            expected.Add($"a{item}");
            if (item % 2 != 0)
                continue;
            expected.Add($"b{item}");
            if (item % 3 == 0)
                expected.Add($"c{item}");
        }
        Create(source, items)
            .Where(x => { calls.Add($"a{x}"); return x % 2 == 0; })
            .Where(x => { calls.Add($"b{x}"); return x % 3 == 0; })
            .Where(x => { calls.Add($"c{x}"); return true; })
            .ToArray();
        Assert.Equal(expected, calls);

        expected.Clear();
        calls.Clear();
        foreach (var item in items)
        {
            expected.Add($"w{item}");
            if (item % 2 != 0)
                continue;
            expected.Add($"s{item}");
            expected.Add($"f{item * 3}");
        }
        Create(source, items)
            .Where(x => { calls.Add($"w{x}"); return x % 2 == 0; })
            .Select(x => { calls.Add($"s{x}"); return x * 3; })
            .Where(x => { calls.Add($"f{x}"); return x % 4 == 0; })
            .ToArray();
        Assert.Equal(expected, calls);
    }

    [Fact]
    public void ToArray_SelectWhere_ReferenceElements()
    {
        string?[] items = ["a", null, "c", null, "e"];

        Assert.Equal<IEnumerable<string?>>(["a", "c", "e"], items.Select(x => x).Where(x => x is not null).ToArray());
        Assert.Same(Array.Empty<string?>(), items.Select(x => x).Where(x => false).ToArray());
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void ToArray_ASizeOtherThanTheElementsThrows(int size)
    {
        var source = new SizedSource<int>([1, 2, 3], size);

        Assert.Throws<InvalidOperationException>(() => source.ToArray());
        Assert.Throws<InvalidOperationException>(() => source.Select(x => x).ToArray());
    }

    [Fact]
    public void ToArray_DisposesTheSource()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);

        source.Select(x => x).ToArray();

        Assert.Equal(1, source.Disposed);
    }

    // ---- ToList

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToList_CopiesTheSource(Source source, int length)
    {
        var items = Items(length);
        var result = Create(source, items).ToList();

        Assert.Equal(items, result);
        Assert.Equal(length, result.Count);
    }

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void ToList_OfAChain(Source source, int length)
    {
        var items = Items(length);
        var expected = new List<int>();
        for (var i = 0; i < items.Length; ++i)
            if ((items[i] + i) % 2 == 0)
                expected.Add(items[i] * 3);

        Assert.Equal(expected, Create(source, items).Where((x, i) => (x + i) % 2 == 0).Select(x => x * 3).ToList());
    }

    [Theory]
    [InlineData(Source.Array)]
    [InlineData(Source.List)]
    [InlineData(Source.Enumerable)]
    public void ToList_Empty(Source source)
    {
        Assert.Empty(Create<int>(source, []).ToList());
        Assert.Empty(Create(source, new[] { 1, 2 }).Where(x => false).ToList());
    }

    [Fact]
    public void ToList_EachCallIsANewList()
    {
        var list = new List<int> { 1, 2, 3 };
        var query = list.Select(x => x);

        Assert.NotSame(list, list.ToList());
        Assert.NotSame(query.ToList(), query.ToList());
    }

    [Fact]
    public void ToList_ReferenceElements()
    {
        string?[] items = ["a", null, "c"];

        Assert.Equal<IEnumerable<string?>>(items, items.Select(x => x).ToList());
    }

    // each shape TryTo takes over a span, against ToArray's result
    [Theory]
    [MemberData(nameof(SourcesAndMaskLengths))]
    public void ToList_OverASpan(Source source, int length)
    {
        var items = Items(length);
        foreach (var query in new[]
        {
            Create(source, items),
            Create(source, items).Where(x => x % 3 != 0),
            Create(source, items).Where((x, i) => (x + i) % 3 != 0),
            Create(source, items).Where((x, i) => (x + i) % 3 != 0).Where(x => x % 2 == 0),
            Create(source, items).Select(x => x * 3),
            Create(source, items).Select((x, i) => x * 3 + i),
            Create(source, items).Select(x => x * 3).Where(x => x % 2 == 0),
            Create(source, items).Select((x, i) => x * 3 + i).Where(x => x % 2 == 0),
            Create(source, items).Where(x => x % 3 != 0).Select(x => x * 3),
            Create(source, items).Where(x => x % 3 != 0).Select(x => x * 3).Where(x => x % 2 == 0),
            Create(source, items).Where(x => x % 3 != 0).Where(x => x % 2 == 0),
            Create(source, items).Where(x => x % 3 != 0).Where(x => x % 2 == 0).Where(x => x % 5 != 0),
            Create(source, items).Where(x => false),
            Create(source, items).Select(x => x).Where(x => false),
        })
        {
            var list = query.ToList();
            Assert.Equal(query.ToArray(), list);
            if (source is Source.Array or Source.List)
                Assert.Equal(list.Count, list.Capacity);
        }
    }

    [Fact]
    public void ToList_DisposesTheSource()
    {
        var source = new TrackingEnumerable<int>([1, 2, 3]);

        source.Select(x => x).ToList();

        Assert.Equal(1, source.Disposed);
    }

    // ---- Sum

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void Sum_EveryType(Source source, int length)
    {
        var items = Items(length);
        var expected = 0;
        foreach (var x in items)
            expected += x;

        Assert.Equal(expected, Create(source, items).Sum());
        Assert.Equal((long)expected, Create(source, Array.ConvertAll(items, x => (long)x)).Sum());
        Assert.Equal((float)expected, Create(source, Array.ConvertAll(items, x => (float)x)).Sum());
        Assert.Equal((double)expected, Create(source, Array.ConvertAll(items, x => (double)x)).Sum());
        Assert.Equal((decimal)expected, Create(source, Array.ConvertAll(items, x => (decimal)x)).Sum());
    }

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void Sum_EveryNullableType_SkippingNulls(Source source, int length)
    {
        var items = Items(length);
        var expected = 0;
        for (var i = 0; i < items.Length; ++i)
            if (i % 3 != 0)
                expected += items[i];

        T?[] Nullable<T>(Func<int, T> convert) where T : struct
        {
            var result = new T?[items.Length];
            for (var i = 0; i < items.Length; ++i)
                result[i] = i % 3 == 0 ? null : convert(items[i]);
            return result;
        }

        Assert.Equal(expected, Create(source, Nullable(x => x)).Sum());
        Assert.Equal(expected, Create(source, Nullable(x => (long)x)).Sum());
        Assert.Equal(expected, Create(source, Nullable(x => (float)x)).Sum());
        Assert.Equal(expected, Create(source, Nullable(x => (double)x)).Sum());
        Assert.Equal(expected, Create(source, Nullable(x => (decimal)x)).Sum());
    }

    [Theory]
    [MemberData(nameof(SourcesAndLengths))]
    public void Sum_EverySelector(Source source, int length)
    {
        var items = Array.ConvertAll(Items(length), x => x.ToString());
        var expected = 0;
        foreach (var x in items)
            expected += int.Parse(x) * 2;

        Assert.Equal(expected, Create(source, items).Sum(x => int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (long)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (float)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (double)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (decimal)int.Parse(x) * 2));

        Assert.Equal(expected, Create(source, items).Sum(x => (int?)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (long?)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (float?)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (double?)int.Parse(x) * 2));
        Assert.Equal(expected, Create(source, items).Sum(x => (decimal?)int.Parse(x) * 2));
    }

    [Fact]
    public void Sum_NullableSelectorSkipsNulls()
    {
        Assert.Equal(4, new[] { 1, 2, 3 }.Sum(x => x == 2 ? null : (int?)x));
        Assert.Equal(0, new[] { 1, 2, 3 }.Sum(x => (int?)null));
    }

    [Fact]
    public void Sum_EmptyIsZero_NullableIsZeroNotNull()
    {
        Assert.Equal(0, Array.Empty<int>().Sum());
        Assert.Equal(0m, Array.Empty<decimal>().Sum());
        Assert.Equal(0, Array.Empty<int?>().Sum());
        Assert.NotNull(Array.Empty<int?>().Sum());
        Assert.NotNull(new int?[] { null, null }.Sum());
        Assert.NotNull(Array.Empty<string>().Sum(x => (double?)1));
    }

    [Fact]
    public void Sum_IntegersOverflowChecked()
    {
        Assert.Throws<OverflowException>(() => new[] { int.MaxValue, 1 }.Sum());
        Assert.Throws<OverflowException>(() => new[] { long.MinValue, -1 }.Sum());
        Assert.Throws<OverflowException>(() => new int?[] { int.MaxValue, null, 1 }.Sum());
        Assert.Throws<OverflowException>(() => new[] { "a", "b" }.Sum(x => int.MaxValue));
        Assert.Throws<OverflowException>(() => new[] { "a", "b" }.Sum(x => (long?)long.MaxValue));
        Assert.Throws<OverflowException>(() => new[] { decimal.MaxValue, 1m }.Sum());

        // pushed through a chain, the overflow still stops the run
        Assert.Throws<OverflowException>(() => new[] { 1, 2 }.Select(x => int.MaxValue).Sum());
    }

    [Fact]
    public void Sum_FloatingPointDoesNotThrow()
    {
        Assert.Equal(double.PositiveInfinity, new[] { double.MaxValue, double.MaxValue }.Sum());
        Assert.Equal(float.PositiveInfinity, new[] { float.MaxValue, float.MaxValue }.Sum());
        Assert.True(double.IsNaN(new[] { double.PositiveInfinity, double.NegativeInfinity }.Sum()));
    }

    // float accumulates in double, so precision lost in float is kept until the end
    [Fact]
    public void Sum_FloatAccumulatesInDouble()
    {
        float[] items = [1e8f, 1f, -1e8f];

        Assert.Equal(1f, items.Sum());
        Assert.Equal(1f, Array.ConvertAll(items, x => (float?)x).Sum());
        Assert.Equal(1f, items.Sum(x => x));
        Assert.Equal(1f, items.Sum(x => (float?)x));
    }

    [Fact]
    public void Sum_RunsTheSelectorOncePerElement()
    {
        var calls = 0;

        new[] { 1, 2, 3 }.Sum(x => { ++calls; return x; });

        Assert.Equal(3, calls);
    }

    [Fact]
    public void Sum_DisposesTheSourceWhenItOverflows()
    {
        var source = new TrackingEnumerable<int>([int.MaxValue, 1, 2]);

        Assert.Throws<OverflowException>(() => source.Sum());
        Assert.Equal(1, source.Disposed);
    }

    // ---- arguments

    [Fact]
    public void NullArguments()
    {
        static void Source(Action action) => Assert.Equal("source", Assert.Throws<ArgumentNullException>(action).ParamName);
        static void Selector(Action action) => Assert.Equal("selector", Assert.Throws<ArgumentNullException>(action).ParamName);

        Source(() => ((IEnumerable<int>)null!).ToArray());
        Source(() => ((IEnumerable<int>)null!).ToList());

        Source(() => ((IEnumerable<int>)null!).Sum());
        Source(() => ((IEnumerable<long>)null!).Sum());
        Source(() => ((IEnumerable<float>)null!).Sum());
        Source(() => ((IEnumerable<double>)null!).Sum());
        Source(() => ((IEnumerable<decimal>)null!).Sum());
        Source(() => ((IEnumerable<int?>)null!).Sum());
        Source(() => ((IEnumerable<long?>)null!).Sum());
        Source(() => ((IEnumerable<float?>)null!).Sum());
        Source(() => ((IEnumerable<double?>)null!).Sum());
        Source(() => ((IEnumerable<decimal?>)null!).Sum());

        IEnumerable<string> nullSource = null!;
        Source(() => nullSource.Sum(x => 1));
        Source(() => nullSource.Sum(x => 1L));
        Source(() => nullSource.Sum(x => 1f));
        Source(() => nullSource.Sum(x => 1d));
        Source(() => nullSource.Sum(x => 1m));
        Source(() => nullSource.Sum(x => (int?)1));
        Source(() => nullSource.Sum(x => (long?)1));
        Source(() => nullSource.Sum(x => (float?)1));
        Source(() => nullSource.Sum(x => (double?)1));
        Source(() => nullSource.Sum(x => (decimal?)1));
        Source(() => nullSource.Sum((Func<string, int>)null!));

        IEnumerable<string> source = ["a"];
        Selector(() => source.Sum((Func<string, int>)null!));
        Selector(() => source.Sum((Func<string, long>)null!));
        Selector(() => source.Sum((Func<string, float>)null!));
        Selector(() => source.Sum((Func<string, double>)null!));
        Selector(() => source.Sum((Func<string, decimal>)null!));
        Selector(() => source.Sum((Func<string, int?>)null!));
        Selector(() => source.Sum((Func<string, long?>)null!));
        Selector(() => source.Sum((Func<string, float?>)null!));
        Selector(() => source.Sum((Func<string, double?>)null!));
        Selector(() => source.Sum((Func<string, decimal?>)null!));
    }
}
