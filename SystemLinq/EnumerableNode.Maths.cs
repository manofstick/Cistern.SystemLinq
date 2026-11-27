namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Chain;
using Cistern.SystemLinq.Maths;
using System;
using System.Collections.Generic;
using System.Numerics;

// Sum, Average, Min and Max: over a span in hand with no filter, System.Linq's span loops (SIMD); with a filter, the
// aggregator pushed the span's survivors (SpanPush); otherwise the push
internal static partial class EnumerableNode
{
    internal static TAccumulator Sum<T, TAccumulator>(EnumerableNode<T> node)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
    {
        if (node.TryGetSpanAndFilter(out var span, out var filter)
            && filter is null)
        {
            return SIMD.Sum<T, TAccumulator>(span);
        }

        return Push<T, TAccumulator, Sum<T, TAccumulator>>(node, span, filter);
    }

    internal static TResult Average<T, TAccumulator, TResult>(EnumerableNode<T> node)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
        where TResult : struct, INumber<TResult>
    {
        if (node.TryGetSpanAndFilter(out var span, out var filter)
            && filter is null)
        {
            if (span.IsEmpty)
                ThrowHelper.ThrowNoElementsException();

            return TResult.CreateChecked(SIMD.Sum<T, TAccumulator>(span)) / TResult.CreateChecked(span.Length);
        }

        return Push<T, TResult, Average<T, TAccumulator, TResult>>(node, span, filter);
    }

    // Min or Max of a number, TPush the aggregator of the push: Extremum, or MinFloat or MaxFloat with their NaN rules
    internal static T Extremum<T, TDirection, TPush>(EnumerableNode<T> node)
        where T : struct, INumber<T>
        where TDirection : struct, IExtremumDirection
        where TPush : IPushEnumerator<T, T>, IConstruct<TPush>, allows ref struct
    {
        if (node.TryGetSpanAndFilter(out var span, out var filter)
            && filter is null)
        {
            if (span.IsEmpty)
                ThrowHelper.ThrowNoElementsException();

            return
                typeof(TDirection) == typeof(Least)
                    ? SIMD.Min(span)
                    : SIMD.Max(span);
        }

        return Push<T, T, TPush>(node, span, filter);
    }

    // Min or Max by a comparer; a span with no filter is MemoryExtensions', as System.Linq's is
    internal static T? Extremum<T, TDirection>(EnumerableNode<T> node, IComparer<T>? comparer)
        where TDirection : struct, IExtremumDirection
    {
        if (node.TryGetSpanAndFilter(out var span, out var filter)
            && filter is null)
        {
            return
                typeof(TDirection) == typeof(Least)
                    ? span.Min(comparer)
                    : span.Max(comparer);
        }

        var filler =
            new Construct<ExtremumComparer<T, TDirection>, IComparer<T>?>(comparer);

        return
            filter is null
                ? node.CreateViaPush<T?, ExtremumComparer<T, TDirection>, Construct<ExtremumComparer<T, TDirection>, IComparer<T>?>>(in filler)
                : SpanPush.Run<T, T?, ExtremumComparer<T, TDirection>, Construct<ExtremumComparer<T, TDirection>, IComparer<T>?>>(span, filter, in filler);
    }

    // an aggregator with no arguments, pushed
    internal static TResult Push<T, TResult, TPush>(EnumerableNode<T> node)
        where TPush : IPushEnumerator<T, TResult>, IConstruct<TPush>, allows ref struct
        =>
            node.TryGetSpanAndFilter(out var span, out var filter)
                ? SpanPush.Run<T, TResult, TPush, Construct<TPush>>(span, filter, default(Construct<TPush>))
                : node.CreateViaPush<TResult, TPush, Construct<TPush>>(default(Construct<TPush>));

    // the push after a TryGetSpanAndFilter answered with a filter, or declined, which left the span empty and no filter
    private static TResult Push<T, TResult, TPush>(EnumerableNode<T> node, ReadOnlySpan<T> span, Delegate? filter)
        where TPush : IPushEnumerator<T, TResult>, IConstruct<TPush>, allows ref struct
        =>
            filter is null
                ? node.CreateViaPush<TResult, TPush, Construct<TPush>>(default(Construct<TPush>))
                : SpanPush.Run<T, TResult, TPush, Construct<TPush>>(span, filter, default(Construct<TPush>));
}
