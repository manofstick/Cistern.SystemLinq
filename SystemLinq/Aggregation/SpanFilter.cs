namespace Cistern.SystemLinq.Aggregation;

using System;
using System.Buffers;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

// the predicate of a Where or an indexed Where, given the element and its index in the source
internal interface ISpanPredicate<T>
{
    bool Invoke(T item, int index);
}

internal readonly struct SpanPredicate<T>(Func<T, bool> predicate) : ISpanPredicate<T>
{
    public bool Invoke(T item, int index) => predicate(item);
}

internal readonly struct IndexedSpanPredicate<T>(Func<T, int, bool> predicate) : ISpanPredicate<T>
{
    public bool Invoke(T item, int index) => predicate(item, index);
}

// no predicate: every element passes
internal readonly struct AllPass<T> : ISpanPredicate<T>
{
    public bool Invoke(T item, int index) => true;
}

// two predicates in turn, a lower Where's then a higher's: the second runs only where the first holds, as the push runs them
internal readonly struct SpanPredicates<T, TFirst, TSecond>(TFirst first, TSecond second) : ISpanPredicate<T>
    where TFirst : ISpanPredicate<T>
    where TSecond : ISpanPredicate<T>
{
    public bool Invoke(T item, int index) =>
        first.Invoke(item, index)
        && second.Invoke(item, index);
}

// the selector of a Select or an indexed Select, given the element and its index in the source
internal interface ISpanSelector<TSource, T>
{
    T Invoke(TSource item, int index);
}

internal readonly struct SpanSelector<TSource, T>(Func<TSource, T> selector) : ISpanSelector<TSource, T>
{
    public T Invoke(TSource item, int index) => selector(item);
}

internal readonly struct IndexedSpanSelector<TSource, T>(Func<TSource, int, T> selector) : ISpanSelector<TSource, T>
{
    public T Invoke(TSource item, int index) => selector(item, index);
}

// Cistern.ValueLinq's Where over a span: the first pass runs the predicate once per
// element, in order, recording each result as a bit in a mask per 32 elements and counting the survivors; the second
// copies the survivors the masks select into a destination exactly their number long. Nothing is allocated but the
// result unless the source is long enough to need rented masks
internal static class SpanFilter
{
    // up to this many masks are kept on the stack (1 KB, covering 8192 elements); beyond it they are rented
    private const int StackMaskCount = 256;

    internal static object WhereTo<T, TPredicate>(ReadOnlySpan<T> source, TPredicate predicate, SpanAllocator<T> allocate)
        where TPredicate : ISpanPredicate<T>
    {
        var maskCount = (source.Length + 31) >> 5;
        uint[]? rented = null;
        Span<uint> masks = maskCount <= StackMaskCount
            ? stackalloc uint[StackMaskCount]
            : (rented = ArrayPool<uint>.Shared.Rent(maskCount));

        try
        {
            masks = masks[..maskCount];
            var count = CollectMasks(source, predicate, masks);
            if (count == 0)
                return allocate(0, out _);

            var result = allocate(count, out var destination);
            if (count == source.Length)
                source.CopyTo(destination);
            else
                Fill(source, masks, destination);
            return result;
        }
        finally
        {
            if (rented != null)
                ArrayPool<uint>.Shared.Return(rented);
        }
    }

    // a Select over a span, with the predicate of a Where below it and the filter of a Where above it, either of which
    // may be null, and either a Func<_, bool> or a Func<_, int, bool>. An indexed filter is given the span's index, so
    // the caller never pairs one with a predicate, below which the index would count the survivors
    internal static object WhereSelectWhereTo<TSource, T, TSelector>(ReadOnlySpan<TSource> source, Delegate? predicate, TSelector selector, Delegate? filter, SpanAllocator<T> allocate)
        where TSelector : ISpanSelector<TSource, T>
    {
        if (source.IsEmpty)
            return allocate(0, out _);

        return
            (predicate, filter) switch
            {
                (null, null) => SelectTo<TSource, T, TSelector>(source, selector, allocate),
                (null, Func<T, bool> f) => WhereSelectWhereTo<TSource, T, AllPass<TSource>, TSelector, SpanPredicate<T>>(source, default, selector, new(f), allocate),
                (null, Func<T, int, bool> f) => WhereSelectWhereTo<TSource, T, AllPass<TSource>, TSelector, IndexedSpanPredicate<T>>(source, default, selector, new(f), allocate),
                (Func<TSource, bool> p, null) => WhereSelectWhereTo<TSource, T, SpanPredicate<TSource>, TSelector, AllPass<T>>(source, new(p), selector, default, allocate),
                (Func<TSource, int, bool> p, null) => WhereSelectWhereTo<TSource, T, IndexedSpanPredicate<TSource>, TSelector, AllPass<T>>(source, new(p), selector, default, allocate),
                (Func<TSource, bool> p, Func<T, bool> f) => WhereSelectWhereTo<TSource, T, SpanPredicate<TSource>, TSelector, SpanPredicate<T>>(source, new(p), selector, new(f), allocate),
                (Func<TSource, int, bool> p, Func<T, bool> f) => WhereSelectWhereTo<TSource, T, IndexedSpanPredicate<TSource>, TSelector, SpanPredicate<T>>(source, new(p), selector, new(f), allocate),
                _ => throw new UnreachableException(),
            };
    }

    private static object SelectTo<TSource, T, TSelector>(ReadOnlySpan<TSource> source, TSelector selector, SpanAllocator<T> allocate)
        where TSelector : ISpanSelector<TSource, T>
    {
        var result = allocate(source.Length, out var destination);
        Fill<TSource, T, TSelector>(source, destination, selector);
        return result;
    }

    // a method of its own, so the result is not live across the loop. Written by the loop's own index, so loop cloning
    // removes both checks, as in System.Linq's Fill; the destination is the source's length. A span is never longer
    // than int.MaxValue, so the index needs no checked arithmetic
    private static void Fill<TSource, T, TSelector>(ReadOnlySpan<TSource> source, Span<T> destination, TSelector selector)
        where TSelector : ISpanSelector<TSource, T>
    {
        for (var i = 0; i < destination.Length; ++i)
            destination[i] = selector.Invoke(source[i], i);
    }

    // a Select over a span, with the predicate of a Where below it and the filter of a Where above it, either of which
    // may be AllPass: per element, in turn, as the push runs them, the predicate, then the selector where it holds, then
    // the filter on the result. The selector's results exist only once it has run, so the survivors are kept in a buffer
    // rented at the source's length, which bounds their number, and copied out into an exact result
    private static object WhereSelectWhereTo<TSource, T, TPredicate, TSelector, TFilter>(ReadOnlySpan<TSource> source, TPredicate predicate, TSelector selector, TFilter filter, SpanAllocator<T> allocate)
        where TPredicate : ISpanPredicate<TSource>
        where TSelector : ISpanSelector<TSource, T>
        where TFilter : ISpanPredicate<T>
    {
        var rented = ArrayPool<T>.Shared.Rent(source.Length);
        var count = 0;
        try
        {
            for (var i = 0; i < source.Length; ++i)
            {
                var element = source[i];
                if (!predicate.Invoke(element, i))
                    continue;

                var item = selector.Invoke(element, i);
                if (filter.Invoke(item, i))
                    rented[count++] = item;
            }

            var result = allocate(count, out var destination);
            rented.AsSpan(0, count).CopyTo(destination);
            return result;
        }
        finally
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                rented.AsSpan(0, count).Clear();
            ArrayPool<T>.Shared.Return(rented);
        }
    }

    private static int CollectMasks<T, TPredicate>(ReadOnlySpan<T> source, TPredicate predicate, Span<uint> masks)
        where TPredicate : ISpanPredicate<T>
    {
        var count = 0;
        for (var m = 0; m < masks.Length; ++m)
        {
            var start = m << 5;
            var end = Math.Min(start + 32, source.Length);
            var mask = 0u;
            for (var i = start; i < end; ++i)
            {
                if (predicate.Invoke(source[i], i))
                    mask |= 1u << (i - start);
            }
            masks[m] = mask;
            count += BitOperations.PopCount(mask);
        }
        return count;
    }

    private static void Fill<T>(ReadOnlySpan<T> source, ReadOnlySpan<uint> masks, Span<T> result)
    {
        var dst = 0;
        for (var m = 0; m < masks.Length; ++m)
        {
            var start = m << 5;
            var mask = masks[m];

            if (mask == uint.MaxValue)
            {
                source.Slice(start, 32).CopyTo(result.Slice(dst, 32));
                dst += 32;
                continue;
            }

            while (mask != 0)
            {
                result[dst++] = source[start + BitOperations.TrailingZeroCount(mask)];
                mask &= mask - 1;
            }
        }
    }
}
