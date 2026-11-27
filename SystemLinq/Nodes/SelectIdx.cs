namespace Cistern.SystemLinq.Nodes;

using Cistern.SystemLinq.Aggregation;
using System;
using System.Diagnostics.CodeAnalysis;

// the index counts in checked arithmetic, as System.Linq's does, so a source longer than int.MaxValue throws
[Operator]
internal static partial class SelectIdx
{
    internal sealed partial class Node<TSource, T> : SystemLinq.EnumerableNode<T>
    {
        [Source] private readonly SystemLinq.EnumerableNode<TSource> _source;
        [Propagate] private readonly Func<TSource, int, T> _selector;

        internal override bool TryGetSize(out int size) => _source.TryGetSize(out size);

        internal override bool TryTo(SpanAllocator<T> allocate, Delegate? filter, [NotNullWhen(true)] out object? result)
        {
            // over a Where, the index counts the survivors, not the span
            if (!_source.TryGetSpanAndFilter(out var source, out var sourceFilter)
                || sourceFilter is not null)
            {
                result = default;
                return false;
            }

            result = SpanFilter.WhereSelectWhereTo(source, null, new IndexedSpanSelector<TSource, T>(_selector), filter, allocate);
            return true;
        }
    }

    internal ref partial struct Push<TSource, T, TResult, TNext>
    {
        private int _index;

        partial void Filled() => _index = -1;

        public bool ProcessNext(TSource input) => _next.ProcessNext(_selector(input, checked(++_index)));
    }

    internal partial struct Pull<TSource, T, TEnumerator>
    {
        private int _index;
        private T _current;

        partial void Filled() => _index = -1;

        public bool MoveNext()
        {
            if (_source.MoveNext())
            {
                _current = _selector(_source.Current, checked(++_index));
                return true;
            }

            _current = default!;
            return false;
        }

        public T Current => _current;

        partial void Release() => _current = default!;
    }
}
