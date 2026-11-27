namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System;
using System.Diagnostics;

// an aggregator pushed the elements of a span in hand (TryGetSpanAndFilter) that pass its filter, by the span's own
// index, as a container pushes its source: a list's span is read without the version check, as System.Linq reads it
internal static class SpanPush
{
    internal static TResult Run<T, TResult, TPush, TFiller>(ReadOnlySpan<T> source, Delegate? filter, in TFiller filler)
        where TPush : IPushEnumerator<T, TResult>, allows ref struct
        where TFiller : IPushFiller<TPush>, allows ref struct
        =>
            filter switch
            {
                null => Run<T, TResult, TPush, TFiller, AllPass<T>>(source, default, in filler),
                Func<T, bool> f => Run<T, TResult, TPush, TFiller, SpanPredicate<T>>(source, new(f), in filler),
                Func<T, int, bool> f => Run<T, TResult, TPush, TFiller, IndexedSpanPredicate<T>>(source, new(f), in filler),
                _ => throw new UnreachableException(),
            };

    private static TResult Run<T, TResult, TPush, TFiller, TPredicate>(ReadOnlySpan<T> source, TPredicate predicate, in TFiller filler)
        where TPush : IPushEnumerator<T, TResult>, allows ref struct
        where TFiller : IPushFiller<TPush>, allows ref struct
        where TPredicate : ISpanPredicate<T>
    {
        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            for (var i = 0; i < source.Length; ++i)
            {
                var item = source[i];
                if (predicate.Invoke(item, i)
                    && !chain.ProcessNext(item))
                {
                    break;
                }
            }

            return chain.GetResult();
        }
        finally
        {
            chain.Dispose();
        }
    }
}
