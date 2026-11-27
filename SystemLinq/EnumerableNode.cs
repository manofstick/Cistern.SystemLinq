namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Chain;
using Cistern.SystemLinq.Containers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Every operator's result and every wrapped source. A node holds its source as an
/// <c>EnumerableNode&lt;TSource&gt;</c>; the concrete types below it are discovered only when a run builds the chain, one
/// call per node.
/// </summary>
internal abstract class EnumerableNode<T> : IEnumerable<T>
{
    // push: TPush is the chain this node's elements go into, not yet built. An operator passes its source a filler of
    // its own wrapping the one it was given; the container at the bottom declares the chain, fills it through the
    // fillers and loops its elements into it
    internal abstract TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
        where TPush : IPushEnumerator<T, TResult>, allows ref struct
        where TFiller : IPushFiller<TPush>, allows ref struct;

    // pull: an operator passes its source a builder of its own wrapping the one it was given; the container at the
    // bottom, where the innermost enumerator type is first known, calls back up through them, each wrapping the type
    // in its own, and the top allocates the chain and fills it in place
    internal abstract TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder)
        where TBuilder : IPullBuilder<TBuilder, T, TResult>, allows ref struct;

    // the exact number of elements a run will deliver, known without running user code or opening the source; a node
    // answers only when it is certain, as a sized aggregator throws on any other number
    internal virtual bool TryGetSize(out int size)
    {
        size = default;
        return false;
    }

    // the elements in hand, for use within the one call: the span's elements that pass the filter, or all of them where
    // there is none. A list's span is read without its version check, as System.Linq reads it. Answered by the
    // containers, with no filter, and by a Where or an indexed Where over one of them, with its predicate. A filter is a
    // Func<T, bool> or a Func<T, int, bool>, the index the span's
    internal virtual bool TryGetSpanAndFilter(out ReadOnlySpan<T> span, out Delegate? filter)
    {
        span = default;
        filter = default;
        return false;
    }

    // the whole of ToArray or ToList, done by the node without a chain where a source's span lets it loop by the
    // source's own index, into the result the allocator gives; user code runs as often and in the order the push would
    // run it. The filter, when given, is a Where's predicate over this node's elements, passed down by the Where above it:
    // a Func<T, bool>, or an indexed Where's Func<T, int, bool>, whose index counts this node's elements
    internal virtual bool TryTo(SpanAllocator<T> allocate, Delegate? filter, [NotNullWhen(true)] out object? result)
    {
        if (filter is null
            && TryGetSpanAndFilter(out var span, out var spanFilter)
            && spanFilter is null)
        {
            result = allocate(span.Length, out var destination);
            span.CopyTo(destination);
            return true;
        }

        result = default;
        return false;
    }

    public IEnumerator<T> GetEnumerator() => CreateViaPull<IEnumerator<T>, EnumeratorBuilder<T>>(default(EnumeratorBuilder<T>));

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

internal static partial class EnumerableNode
{
    // the one type test on a source, made when an operator or aggregation is called; the caller has checked for null
    internal static EnumerableNode<T> From<T>(IEnumerable<T> source) =>
        source switch
        {
            EnumerableNode<T> node => node,
            T[] array => new ArrayNode<T>(array),
            List<T> list => new ListNode<T>(list),
            _ => new EnumeratorNode<T>(source),
        };

    internal static T[] ToArray<T>(EnumerableNode<T> node) =>
        node.TryTo(SpanAllocators.Array, null, out var array)
            ? (T[])array
            : node.TryGetSize(out var size)
                ? node.CreateViaPush<T[], Aggregation.ToSizedArray<T>, Construct<Aggregation.ToSizedArray<T>, int>>(new Construct<Aggregation.ToSizedArray<T>, int>(size))
                : node.CreateViaPush<T[], Aggregation.ToArray<T>, Construct<Aggregation.ToArray<T>>>(default(Construct<Aggregation.ToArray<T>>));

    internal static List<T> ToList<T>(EnumerableNode<T> node) =>
        node.TryTo(SpanAllocators.List, null, out var list)
            ? (List<T>)list
            : node.CreateViaPush<List<T>, Aggregation.ToList<T>, Construct<Aggregation.ToList<T>>>(default(Construct<Aggregation.ToList<T>>));
}
