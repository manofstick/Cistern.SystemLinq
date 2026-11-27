namespace Cistern.SystemLinq.Nodes;

using Cistern.SystemLinq.Aggregation;
using System;
using System.Diagnostics.CodeAnalysis;

// the selector runs in MoveNext and its result is held, so it runs once per element however often Current is read
[Operator]
internal static partial class Select
{
    internal sealed partial class Node<TSource, T> : SystemLinq.EnumerableNode<T>
    {
        [Source] private readonly SystemLinq.EnumerableNode<TSource> _source;
        [Propagate] private readonly Func<TSource, T> _selector;

        internal override bool TryGetSize(out int size) => _source.TryGetSize(out size);

        // over a Where, an indexed filter's index would count the survivors, not the span
        internal override bool TryTo(SpanAllocator<T> allocate, Delegate? filter, [NotNullWhen(true)] out object? result)
        {
            if (!_source.TryGetSpanAndFilter(out var source, out var sourceFilter)
                || (sourceFilter is not null
                    && filter is Func<T, int, bool>))
            {
                result = default;
                return false;
            }

            result = SpanFilter.WhereSelectWhereTo(source, sourceFilter, new SpanSelector<TSource, T>(_selector), filter, allocate);
            return true;
        }
    }

    internal ref partial struct Push<TSource, T, TResult, TNext>
    {
        public bool ProcessNext(TSource input) => _next.ProcessNext(_selector(input));
    }

    internal partial struct Pull<TSource, T, TEnumerator>
    {
        private T _current;

        public bool MoveNext()
        {
            if (_source.MoveNext())
            {
                _current = _selector(_source.Current);
                return true;
            }

            _current = default!;
            return false;
        }

        public T Current => _current;

        partial void Release() => _current = default!;
    }
}
