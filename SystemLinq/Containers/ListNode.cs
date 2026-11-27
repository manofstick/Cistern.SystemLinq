namespace Cistern.SystemLinq.Containers;

using Cistern.SystemLinq.Chain;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// pushed and pulled through the list's own enumerator, so a list changed while it is enumerated throws
internal sealed class ListNode<T>(List<T> list) : SystemLinq.EnumerableNode<T>
{
    private readonly List<T> _list = list;

    internal override bool TryGetSize(out int size)
    {
        size = _list.Count;
        return true;
    }

    internal override bool TryGetSpanAndFilter(out ReadOnlySpan<T> span, out Delegate? filter)
    {
        filter = default;
        span = CollectionsMarshal.AsSpan(_list);
        return true;
    }

    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            foreach (var item in _list)
            {
                if (!chain.ProcessNext(item))
                    break;
            }

            return chain.GetResult();
        }
        finally
        {
            chain.Dispose();
        }
    }

    internal override TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder) =>
        TBuilder.Build<Pull, PullFiller>(in builder, new PullFiller(_list));

    // the list's enumerator is taken at Start, so a change made between GetEnumerator and the first MoveNext is seen
    // rather than thrown on; disposing the default enumerator of a chain never started does nothing
    internal struct Pull : IPullEnumerator<T>
    {
        internal List<T> _list;
        private List<T>.Enumerator _enumerator;

        public void Start() => _enumerator = _list.GetEnumerator();

        public bool MoveNext() => _enumerator.MoveNext();

        public T Current => _enumerator.Current;

        public void Dispose() => _enumerator.Dispose();
    }

    private readonly ref struct PullFiller(List<T> list) : IPullFiller<Pull>
    {
        public void Fill(ref Pull target) => target._list = list;
    }
}
