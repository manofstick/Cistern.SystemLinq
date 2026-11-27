namespace Cistern.SystemLinq.Containers;

using Cistern.SystemLinq.Chain;
using System.Collections.Generic;

internal sealed class EnumeratorNode<T>(IEnumerable<T> source) : SystemLinq.EnumerableNode<T>
{
    private readonly IEnumerable<T> _source = source;

    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            foreach (var item in _source)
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
        TBuilder.Build<Pull, PullFiller>(in builder, new PullFiller(_source));

    // the source's enumerator is taken at Start, so an enumerator disposed without being moved never opens the source
    internal struct Pull : IPullEnumerator<T>
    {
        internal IEnumerable<T> _source;
        private IEnumerator<T>? _enumerator;

        public void Start() => _enumerator = _source.GetEnumerator();

        public bool MoveNext() => _enumerator!.MoveNext();

        public T Current => _enumerator!.Current;

        public void Dispose() => _enumerator?.Dispose();
    }

    internal readonly ref struct PullFiller(IEnumerable<T> source) : IPullFiller<Pull>
    {
        public void Fill(ref Pull target) => target._source = source;
    }
}
