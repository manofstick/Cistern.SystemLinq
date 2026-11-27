namespace Cistern.SystemLinq.Nodes;

using Cistern.SystemLinq.Aggregation;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// the index counts every element of the source, in checked arithmetic, as System.Linq's does
[Operator]
internal static partial class WhereIdx
{
    internal sealed partial class Node<T> : SystemLinq.EnumerableNode<T>
    {
        [Source] private readonly SystemLinq.EnumerableNode<T> _source;
        [Propagate] private readonly Func<T, int, bool> _predicate;

        // directly over a span, the index is the span's; over a Where, it would count the survivors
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

        // over a span, the two passes, with the predicate of a Where above; over a Select, which keeps every element and
        // so the index, the source is asked to filter by this predicate. Over a Where the index would count the
        // survivors, as would an indexed filter from above
        internal override bool TryTo(SpanAllocator<T> allocate, Delegate? filter, [NotNullWhen(true)] out object? result)
        {
            if (filter is Func<T, int, bool>)
            {
                result = default;
                return false;
            }

            if (_source.TryGetSpanAndFilter(out var source, out var sourceFilter))
            {
                if (sourceFilter is not null)
                {
                    result = default;
                    return false;
                }

                var predicate =
                    new IndexedSpanPredicate<T>(_predicate);

                result =
                    filter switch
                    {
                        null => SpanFilter.WhereTo(source, predicate, allocate),
                        Func<T, bool> f => SpanFilter.WhereTo(source, new SpanPredicates<T, IndexedSpanPredicate<T>, SpanPredicate<T>>(predicate, new(f)), allocate),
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
        private int _index;

        partial void Filled() => _index = -1;

        public bool ProcessNext(T input) =>
            !_predicate(input, checked(++_index))
            || _next.ProcessNext(input);
    }

    internal partial struct Pull<T, TEnumerator>
    {
        private int _index;
        private T _current;

        partial void Filled() => _index = -1;

        public bool MoveNext()
        {
            while (_source.MoveNext())
            {
                var item = _source.Current;
                if (_predicate(item, checked(++_index)))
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
