namespace Cistern.SystemLinq.Nodes;

using Cistern.SystemLinq.Aggregation;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

[Operator]
internal static partial class Where
{
    internal sealed partial class Node<T> : SystemLinq.EnumerableNode<T>
    {
        [Source] private readonly SystemLinq.EnumerableNode<T> _source;
        [Propagate] private readonly Func<T, bool> _predicate;

        // one filter only: over a Where, combining the two would allocate
        internal override bool TryGetSpanAndFilter(out ReadOnlySpan<T> span, out Delegate? filter)
        {
            if (_source.TryGetSpanAndFilter(out span, out var sourceFilter)
                && sourceFilter is null)
            {
                filter = _predicate;
                return true;
            }

            span = default;
            filter = default;
            return false;
        }

        // over a span, the two passes, with the predicates of a Where or an indexed Where below and a Where above this
        // one, each tested where the ones before it hold; over a Select, the source is asked to filter by this predicate.
        // Never four: a Where with a filter from above and no span below declines. An indexed filter from above is
        // declined, its index counting this Where's survivors
        internal override bool TryTo(SpanAllocator<T> allocate, Delegate? filter, [NotNullWhen(true)] out object? result)
        {
            if (filter is Func<T, int, bool>)
            {
                result = default;
                return false;
            }

            if (_source.TryGetSpanAndFilter(out var source, out var sourceFilter))
            {
                var predicate =
                    new SpanPredicate<T>(_predicate);

                result =
                    (sourceFilter, filter) switch
                    {
                        (null, null) => SpanFilter.WhereTo(source, predicate, allocate),
                        (null, Func<T, bool> f) => SpanFilter.WhereTo(source, new SpanPredicates<T, SpanPredicate<T>, SpanPredicate<T>>(predicate, new(f)), allocate),
                        (Func<T, bool> s, null) => SpanFilter.WhereTo(source, new SpanPredicates<T, SpanPredicate<T>, SpanPredicate<T>>(new(s), predicate), allocate),
                        (Func<T, int, bool> s, null) => SpanFilter.WhereTo(source, new SpanPredicates<T, IndexedSpanPredicate<T>, SpanPredicate<T>>(new(s), predicate), allocate),
                        (Func<T, bool> s, Func<T, bool> f) => SpanFilter.WhereTo(source, new SpanPredicates<T, SpanPredicates<T, SpanPredicate<T>, SpanPredicate<T>>, SpanPredicate<T>>(new(new(s), predicate), new(f)), allocate),
                        (Func<T, int, bool> s, Func<T, bool> f) => SpanFilter.WhereTo(source, new SpanPredicates<T, SpanPredicates<T, IndexedSpanPredicate<T>, SpanPredicate<T>>, SpanPredicate<T>>(new(new(s), predicate), new(f)), allocate),
                        _ => throw new UnreachableException(),
                    };

                return true;
            }

            if (filter is null)
                return _source.TryTo(allocate, _predicate, out result);

            result = default;
            return false;
        }
    }

    internal ref partial struct Push<T, TResult, TNext>
    {
        public bool ProcessNext(T input) =>
            !_predicate(input)
            || _next.ProcessNext(input);
    }

    internal partial struct Pull<T, TEnumerator>
    {
        private T _current;

        public bool MoveNext()
        {
            while (_source.MoveNext())
            {
                var item = _source.Current;
                if (_predicate(item))
                {
                    _current = item;
                    return true;
                }
            }

            _current = default!;
            return false;
        }

        public T Current => _current;

        partial void Release() => _current = default!;
    }
}
