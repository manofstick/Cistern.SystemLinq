namespace Cistern.SystemLinq;

// System.Linq's surface not yet implemented by Cistern, forwarded to System.Linq. An overload's forward is deleted
// when Cistern implements it; when this file is empty the surface is complete.
public static partial class Enumerable
{
    public static TAccumulate Aggregate<TSource, TAccumulate>(this global::System.Collections.Generic.IEnumerable<TSource> source, TAccumulate seed, global::System.Func<TAccumulate, TSource, TAccumulate> func) =>
        global::System.Linq.Enumerable.Aggregate<TSource, TAccumulate>(source, seed, func);

    public static TResult Aggregate<TSource, TAccumulate, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, TAccumulate seed, global::System.Func<TAccumulate, TSource, TAccumulate> func, global::System.Func<TAccumulate, TResult> resultSelector) =>
        global::System.Linq.Enumerable.Aggregate<TSource, TAccumulate, TResult>(source, seed, func, resultSelector);

    public static TSource Aggregate<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TSource, TSource> func) =>
        global::System.Linq.Enumerable.Aggregate<TSource>(source, func);

    public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TAccumulate>> AggregateBy<TSource, TKey, TAccumulate>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, TAccumulate seed, global::System.Func<TAccumulate, TSource, TAccumulate> func, global::System.Collections.Generic.IEqualityComparer<TKey>? keyComparer = null) where TKey : notnull =>
        global::System.Linq.Enumerable.AggregateBy<TSource, TKey, TAccumulate>(source, keySelector, seed, func, keyComparer);

    public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TAccumulate>> AggregateBy<TSource, TKey, TAccumulate>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TKey, TAccumulate> seedSelector, global::System.Func<TAccumulate, TSource, TAccumulate> func, global::System.Collections.Generic.IEqualityComparer<TKey>? keyComparer = null) where TKey : notnull =>
        global::System.Linq.Enumerable.AggregateBy<TSource, TKey, TAccumulate>(source, keySelector, seedSelector, func, keyComparer);

    public static bool All<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.All<TSource>(source, predicate);

    public static bool Any<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Any<TSource>(source);

    public static bool Any<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.Any<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<TSource> Append<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource element) =>
        global::System.Linq.Enumerable.Append<TSource>(source, element);

    public static global::System.Collections.Generic.IEnumerable<TSource> AsEnumerable<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.AsEnumerable<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<TResult> Cast<TResult>(this global::System.Collections.IEnumerable source) =>
        global::System.Linq.Enumerable.Cast<TResult>(source);

    public static global::System.Collections.Generic.IEnumerable<TSource[]> Chunk<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int size) =>
        global::System.Linq.Enumerable.Chunk<TSource>(source, size);

    public static global::System.Collections.Generic.IEnumerable<TSource> Concat<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second) =>
        global::System.Linq.Enumerable.Concat<TSource>(first, second);

    public static bool Contains<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource value) =>
        global::System.Linq.Enumerable.Contains<TSource>(source, value);

    public static bool Contains<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource value, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.Contains<TSource>(source, value, comparer);

    public static int Count<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Count<TSource>(source);

    public static int Count<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.Count<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, int>> CountBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? keyComparer = null) where TKey : notnull =>
        global::System.Linq.Enumerable.CountBy<TSource, TKey>(source, keySelector, keyComparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> DefaultIfEmpty<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource defaultValue) =>
        global::System.Linq.Enumerable.DefaultIfEmpty<TSource>(source, defaultValue);

    public static global::System.Collections.Generic.IEnumerable<TSource?> DefaultIfEmpty<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.DefaultIfEmpty<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<TSource> Distinct<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Distinct<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<TSource> Distinct<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.Distinct<TSource>(source, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> DistinctBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.DistinctBy<TSource, TKey>(source, keySelector);

    public static global::System.Collections.Generic.IEnumerable<TSource> DistinctBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.DistinctBy<TSource, TKey>(source, keySelector, comparer);

    public static TSource ElementAt<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Index index) =>
        global::System.Linq.Enumerable.ElementAt<TSource>(source, index);

    public static TSource ElementAt<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int index) =>
        global::System.Linq.Enumerable.ElementAt<TSource>(source, index);

    public static TSource? ElementAtOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Index index) =>
        global::System.Linq.Enumerable.ElementAtOrDefault<TSource>(source, index);

    public static TSource? ElementAtOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int index) =>
        global::System.Linq.Enumerable.ElementAtOrDefault<TSource>(source, index);

    public static global::System.Collections.Generic.IEnumerable<TResult> Empty<TResult>() =>
        global::System.Linq.Enumerable.Empty<TResult>();

    public static global::System.Collections.Generic.IEnumerable<TSource> Except<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second) =>
        global::System.Linq.Enumerable.Except<TSource>(first, second);

    public static global::System.Collections.Generic.IEnumerable<TSource> Except<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.Except<TSource>(first, second, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> ExceptBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TKey> second, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.ExceptBy<TSource, TKey>(first, second, keySelector);

    public static global::System.Collections.Generic.IEnumerable<TSource> ExceptBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TKey> second, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.ExceptBy<TSource, TKey>(first, second, keySelector, comparer);

    public static TSource First<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.First<TSource>(source);

    public static TSource First<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.First<TSource>(source, predicate);

    public static TSource FirstOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource defaultValue) =>
        global::System.Linq.Enumerable.FirstOrDefault<TSource>(source, defaultValue);

    public static TSource FirstOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate, TSource defaultValue) =>
        global::System.Linq.Enumerable.FirstOrDefault<TSource>(source, predicate, defaultValue);

    public static TSource? FirstOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.FirstOrDefault<TSource>(source);

    public static TSource? FirstOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.FirstOrDefault<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<(TOuter? Outer, TInner? Inner)> FullJoin<TOuter, TInner, TKey>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.FullJoin<TOuter, TInner, TKey>(outer, inner, outerKeySelector, innerKeySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> FullJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter?, TInner?, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.FullJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector, global::System.Func<TKey, global::System.Collections.Generic.IEnumerable<TElement>, TResult> resultSelector) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TElement, TResult>(source, keySelector, elementSelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector, global::System.Func<TKey, global::System.Collections.Generic.IEnumerable<TElement>, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TElement, TResult>(source, keySelector, elementSelector, resultSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TKey, global::System.Collections.Generic.IEnumerable<TSource>, TResult> resultSelector) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TResult>(source, keySelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TKey, global::System.Collections.Generic.IEnumerable<TSource>, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TResult>(source, keySelector, resultSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TElement>(source, keySelector, elementSelector);

    public static global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey, TElement>(source, keySelector, elementSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey>(source, keySelector);

    public static global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.GroupBy<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, global::System.Collections.Generic.IEnumerable<TInner>, TResult> resultSelector) =>
        global::System.Linq.Enumerable.GroupJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, global::System.Collections.Generic.IEnumerable<TInner>, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.GroupJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<TOuter, TInner>> GroupJoin<TOuter, TInner, TKey>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.GroupJoin<TOuter, TInner, TKey>(outer, inner, outerKeySelector, innerKeySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<(int Index, TSource Item)> Index<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Index<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<T> InfiniteSequence<T>(T start, T step) where T : global::System.Numerics.IAdditionOperators<T, T, T> =>
        global::System.Linq.Enumerable.InfiniteSequence<T>(start, step);

    public static global::System.Collections.Generic.IEnumerable<TSource> Intersect<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second) =>
        global::System.Linq.Enumerable.Intersect<TSource>(first, second);

    public static global::System.Collections.Generic.IEnumerable<TSource> Intersect<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.Intersect<TSource>(first, second, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> IntersectBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TKey> second, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.IntersectBy<TSource, TKey>(first, second, keySelector);

    public static global::System.Collections.Generic.IEnumerable<TSource> IntersectBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TKey> second, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.IntersectBy<TSource, TKey>(first, second, keySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<(TOuter Outer, TInner Inner)> Join<TOuter, TInner, TKey>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.Join<TOuter, TInner, TKey>(outer, inner, outerKeySelector, innerKeySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, TInner, TResult> resultSelector) =>
        global::System.Linq.Enumerable.Join<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, TInner, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.Join<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    public static TSource Last<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Last<TSource>(source);

    public static TSource Last<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.Last<TSource>(source, predicate);

    public static TSource LastOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource defaultValue) =>
        global::System.Linq.Enumerable.LastOrDefault<TSource>(source, defaultValue);

    public static TSource LastOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate, TSource defaultValue) =>
        global::System.Linq.Enumerable.LastOrDefault<TSource>(source, predicate, defaultValue);

    public static TSource? LastOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.LastOrDefault<TSource>(source);

    public static TSource? LastOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.LastOrDefault<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<(TOuter Outer, TInner? Inner)> LeftJoin<TOuter, TInner, TKey>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.LeftJoin<TOuter, TInner, TKey>(outer, inner, outerKeySelector, innerKeySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> LeftJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, TInner?, TResult> resultSelector) =>
        global::System.Linq.Enumerable.LeftJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> LeftJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter, TInner?, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.LeftJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    public static long LongCount<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.LongCount<TSource>(source);

    public static long LongCount<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.LongCount<TSource>(source, predicate);

    public static TSource? MaxBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.MaxBy<TSource, TKey>(source, keySelector);

    public static TSource? MaxBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.MaxBy<TSource, TKey>(source, keySelector, comparer);

    public static TSource? MinBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.MinBy<TSource, TKey>(source, keySelector);

    public static TSource? MinBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.MinBy<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> OfType<TResult>(this global::System.Collections.IEnumerable source) =>
        global::System.Linq.Enumerable.OfType<TResult>(source);

    public static global::System.Linq.IOrderedEnumerable<T> Order<T>(this global::System.Collections.Generic.IEnumerable<T> source) =>
        global::System.Linq.Enumerable.Order<T>(source);

    public static global::System.Linq.IOrderedEnumerable<T> Order<T>(this global::System.Collections.Generic.IEnumerable<T> source, global::System.Collections.Generic.IComparer<T>? comparer) =>
        global::System.Linq.Enumerable.Order<T>(source, comparer);

    public static global::System.Linq.IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.OrderBy<TSource, TKey>(source, keySelector);

    public static global::System.Linq.IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.OrderBy<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Linq.IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.OrderByDescending<TSource, TKey>(source, keySelector);

    public static global::System.Linq.IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.OrderByDescending<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Linq.IOrderedEnumerable<T> OrderDescending<T>(this global::System.Collections.Generic.IEnumerable<T> source) =>
        global::System.Linq.Enumerable.OrderDescending<T>(source);

    public static global::System.Linq.IOrderedEnumerable<T> OrderDescending<T>(this global::System.Collections.Generic.IEnumerable<T> source, global::System.Collections.Generic.IComparer<T>? comparer) =>
        global::System.Linq.Enumerable.OrderDescending<T>(source, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> Prepend<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource element) =>
        global::System.Linq.Enumerable.Prepend<TSource>(source, element);

    public static global::System.Collections.Generic.IEnumerable<int> Range(int start, int count) =>
        global::System.Linq.Enumerable.Range(start, count);

    public static global::System.Collections.Generic.IEnumerable<TResult> Repeat<TResult>(TResult element, int count) =>
        global::System.Linq.Enumerable.Repeat<TResult>(element, count);

    public static global::System.Collections.Generic.IEnumerable<TSource> Reverse<TSource>(this TSource[] source) =>
        global::System.Linq.Enumerable.Reverse<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<TSource> Reverse<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Reverse<TSource>(source);

    public static global::System.Collections.Generic.IEnumerable<(TOuter? Outer, TInner Inner)> RightJoin<TOuter, TInner, TKey>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer = null) =>
        global::System.Linq.Enumerable.RightJoin<TOuter, TInner, TKey>(outer, inner, outerKeySelector, innerKeySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> RightJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter?, TInner, TResult> resultSelector) =>
        global::System.Linq.Enumerable.RightJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> RightJoin<TOuter, TInner, TKey, TResult>(this global::System.Collections.Generic.IEnumerable<TOuter> outer, global::System.Collections.Generic.IEnumerable<TInner> inner, global::System.Func<TOuter, TKey> outerKeySelector, global::System.Func<TInner, TKey> innerKeySelector, global::System.Func<TOuter?, TInner, TResult> resultSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.RightJoin<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, global::System.Collections.Generic.IEnumerable<TCollection>> collectionSelector, global::System.Func<TSource, TCollection, TResult> resultSelector) =>
        global::System.Linq.Enumerable.SelectMany<TSource, TCollection, TResult>(source, collectionSelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, int, global::System.Collections.Generic.IEnumerable<TCollection>> collectionSelector, global::System.Func<TSource, TCollection, TResult> resultSelector) =>
        global::System.Linq.Enumerable.SelectMany<TSource, TCollection, TResult>(source, collectionSelector, resultSelector);

    public static global::System.Collections.Generic.IEnumerable<TResult> SelectMany<TSource, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, global::System.Collections.Generic.IEnumerable<TResult>> selector) =>
        global::System.Linq.Enumerable.SelectMany<TSource, TResult>(source, selector);

    public static global::System.Collections.Generic.IEnumerable<TResult> SelectMany<TSource, TResult>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, int, global::System.Collections.Generic.IEnumerable<TResult>> selector) =>
        global::System.Linq.Enumerable.SelectMany<TSource, TResult>(source, selector);

    public static global::System.Collections.Generic.IEnumerable<T> Sequence<T>(T start, T endInclusive, T step) where T : global::System.Numerics.INumber<T> =>
        global::System.Linq.Enumerable.Sequence<T>(start, endInclusive, step);

    public static bool SequenceEqual<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second) =>
        global::System.Linq.Enumerable.SequenceEqual<TSource>(first, second);

    public static bool SequenceEqual<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.SequenceEqual<TSource>(first, second, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> Shuffle<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Shuffle<TSource>(source);

    public static TSource Single<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.Single<TSource>(source);

    public static TSource Single<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.Single<TSource>(source, predicate);

    public static TSource SingleOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, TSource defaultValue) =>
        global::System.Linq.Enumerable.SingleOrDefault<TSource>(source, defaultValue);

    public static TSource SingleOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate, TSource defaultValue) =>
        global::System.Linq.Enumerable.SingleOrDefault<TSource>(source, predicate, defaultValue);

    public static TSource? SingleOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.SingleOrDefault<TSource>(source);

    public static TSource? SingleOrDefault<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.SingleOrDefault<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<TSource> Skip<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int count) =>
        global::System.Linq.Enumerable.Skip<TSource>(source, count);

    public static global::System.Collections.Generic.IEnumerable<TSource> SkipLast<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int count) =>
        global::System.Linq.Enumerable.SkipLast<TSource>(source, count);

    public static global::System.Collections.Generic.IEnumerable<TSource> SkipWhile<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.SkipWhile<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<TSource> SkipWhile<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, int, bool> predicate) =>
        global::System.Linq.Enumerable.SkipWhile<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<TSource> Take<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Range range) =>
        global::System.Linq.Enumerable.Take<TSource>(source, range);

    public static global::System.Collections.Generic.IEnumerable<TSource> Take<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int count) =>
        global::System.Linq.Enumerable.Take<TSource>(source, count);

    public static global::System.Collections.Generic.IEnumerable<TSource> TakeLast<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, int count) =>
        global::System.Linq.Enumerable.TakeLast<TSource>(source, count);

    public static global::System.Collections.Generic.IEnumerable<TSource> TakeWhile<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, bool> predicate) =>
        global::System.Linq.Enumerable.TakeWhile<TSource>(source, predicate);

    public static global::System.Collections.Generic.IEnumerable<TSource> TakeWhile<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, int, bool> predicate) =>
        global::System.Linq.Enumerable.TakeWhile<TSource>(source, predicate);

    public static global::System.Linq.IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this global::System.Linq.IOrderedEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.ThenBy<TSource, TKey>(source, keySelector);

    public static global::System.Linq.IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this global::System.Linq.IOrderedEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.ThenBy<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Linq.IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this global::System.Linq.IOrderedEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.ThenByDescending<TSource, TKey>(source, keySelector);

    public static global::System.Linq.IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this global::System.Linq.IOrderedEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.ThenByDescending<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Collections.Generic.Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TSource, TKey, TElement>(source, keySelector, elementSelector);

    public static global::System.Collections.Generic.Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TSource, TKey, TElement>(source, keySelector, elementSelector, comparer);

    public static global::System.Collections.Generic.Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TSource, TKey>(source, keySelector);

    public static global::System.Collections.Generic.Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TSource, TKey>(source, keySelector, comparer);

    public static global::System.Collections.Generic.Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this global::System.Collections.Generic.IEnumerable<(TKey Key, TValue Value)> source) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TKey, TValue>(source);

    public static global::System.Collections.Generic.Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this global::System.Collections.Generic.IEnumerable<(TKey Key, TValue Value)> source, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TKey, TValue>(source, comparer);

    public static global::System.Collections.Generic.Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>> source) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TKey, TValue>(source);

    public static global::System.Collections.Generic.Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>> source, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) where TKey : notnull =>
        global::System.Linq.Enumerable.ToDictionary<TKey, TValue>(source, comparer);

    public static global::System.Collections.Generic.HashSet<TSource> ToHashSet<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source) =>
        global::System.Linq.Enumerable.ToHashSet<TSource>(source);

    public static global::System.Collections.Generic.HashSet<TSource> ToHashSet<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.ToHashSet<TSource>(source, comparer);

    public static global::System.Linq.ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector) =>
        global::System.Linq.Enumerable.ToLookup<TSource, TKey, TElement>(source, keySelector, elementSelector);

    public static global::System.Linq.ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Func<TSource, TElement> elementSelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.ToLookup<TSource, TKey, TElement>(source, keySelector, elementSelector, comparer);

    public static global::System.Linq.ILookup<TKey, TSource> ToLookup<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.ToLookup<TSource, TKey>(source, keySelector);

    public static global::System.Linq.ILookup<TKey, TSource> ToLookup<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> source, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.ToLookup<TSource, TKey>(source, keySelector, comparer);

    public static bool TryGetNonEnumeratedCount<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> source, out int count) =>
        global::System.Linq.Enumerable.TryGetNonEnumeratedCount<TSource>(source, out count);

    public static global::System.Collections.Generic.IEnumerable<TSource> Union<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second) =>
        global::System.Linq.Enumerable.Union<TSource>(first, second);

    public static global::System.Collections.Generic.IEnumerable<TSource> Union<TSource>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Collections.Generic.IEqualityComparer<TSource>? comparer) =>
        global::System.Linq.Enumerable.Union<TSource>(first, second, comparer);

    public static global::System.Collections.Generic.IEnumerable<TSource> UnionBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Func<TSource, TKey> keySelector) =>
        global::System.Linq.Enumerable.UnionBy<TSource, TKey>(first, second, keySelector);

    public static global::System.Collections.Generic.IEnumerable<TSource> UnionBy<TSource, TKey>(this global::System.Collections.Generic.IEnumerable<TSource> first, global::System.Collections.Generic.IEnumerable<TSource> second, global::System.Func<TSource, TKey> keySelector, global::System.Collections.Generic.IEqualityComparer<TKey>? comparer) =>
        global::System.Linq.Enumerable.UnionBy<TSource, TKey>(first, second, keySelector, comparer);

    public static global::System.Collections.Generic.IEnumerable<(TFirst First, TSecond Second)> Zip<TFirst, TSecond>(this global::System.Collections.Generic.IEnumerable<TFirst> first, global::System.Collections.Generic.IEnumerable<TSecond> second) =>
        global::System.Linq.Enumerable.Zip<TFirst, TSecond>(first, second);

    public static global::System.Collections.Generic.IEnumerable<(TFirst First, TSecond Second, TThird Third)> Zip<TFirst, TSecond, TThird>(this global::System.Collections.Generic.IEnumerable<TFirst> first, global::System.Collections.Generic.IEnumerable<TSecond> second, global::System.Collections.Generic.IEnumerable<TThird> third) =>
        global::System.Linq.Enumerable.Zip<TFirst, TSecond, TThird>(first, second, third);

    public static global::System.Collections.Generic.IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(this global::System.Collections.Generic.IEnumerable<TFirst> first, global::System.Collections.Generic.IEnumerable<TSecond> second, global::System.Func<TFirst, TSecond, TResult> resultSelector) =>
        global::System.Linq.Enumerable.Zip<TFirst, TSecond, TResult>(first, second, resultSelector);
}
