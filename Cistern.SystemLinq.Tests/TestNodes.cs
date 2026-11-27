namespace Cistern.Tests;

using Cistern.SystemLinq;
using Cistern.SystemLinq.Chain;
using System;
using System.Collections.Generic;

// what the test nodes saw: each node's chain-building calls, and each disposal of a source or aggregator
sealed class Log
{
    public int CreateViaPush;
    public int CreateViaPull;
    public int SourceDisposed;
    public int AggregatorDisposed;
}

// a container over an array answering TryGetSize with a size of the test's choosing, so a wrong one can be given
sealed class SizedSource<T>(T[] items, int size) : EnumerableNode<T>
{
    internal override bool TryGetSize(out int answer)
    {
        answer = size;
        return true;
    }

    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            for (var i = 0; i < items.Length; ++i)
            {
                if (!chain.ProcessNext(items[i]))
                    break;
            }

            return chain.GetResult();
        }
        finally
        {
            chain.Dispose();
        }
    }

    internal override TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder) => throw new NotSupportedException();
}

// a container over an array, recording its calls
sealed class TestSource<T>(T[] items, Log log, int throwAt = -1) : EnumerableNode<T>
{
    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        ++log.CreateViaPush;

        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            try
            {
                for (var i = 0; i < items.Length; ++i)
                {
                    if (i == throwAt)
                        throw new TestException();
                    if (!chain.ProcessNext(items[i]))
                        break;
                }
            }
            finally
            {
                ++log.SourceDisposed;
            }

            return chain.GetResult();
        }
        finally
        {
            chain.Dispose();
        }
    }

    internal override TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder)
    {
        ++log.CreateViaPull;
        return TBuilder.Build<Pull, PullFiller>(in builder, new PullFiller(items, log, throwAt));
    }

    internal struct Pull : IPullEnumerator<T>
    {
        internal T[] _items;
        internal Log _log;
        internal int _throwAt;
        private int _index;
        private T _current;

        public void Start() { }

        public bool MoveNext()
        {
            if (_index == _throwAt)
                throw new TestException();
            if (_index < _items.Length)
            {
                _current = _items[_index++];
                return true;
            }
            return false;
        }

        public T Current => _current;

        public void Dispose() => ++_log.SourceDisposed;
    }

    private readonly ref struct PullFiller(T[] items, Log log, int throwAt) : IPullFiller<Pull>
    {
        public void Fill(ref Pull target)
        {
            target._items = items;
            target._log = log;
            target._throwAt = throwAt;
        }
    }
}

// an operator that passes every element on unchanged, through its own forwarder and enumerator, so a chain of them
// exercises the builders, fillers and ErasedRef at depth
sealed class TestIdentity<T>(EnumerableNode<T> source, Log log) : EnumerableNode<T>
{
    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        ++log.CreateViaPush;
        return source.CreateViaPush<TResult, Push<TResult, TPush>, PushFiller<TResult, TPush, TFiller>>(new PushFiller<TResult, TPush, TFiller>(in filler));
    }

    internal ref struct Push<TResult, TNext> : IPushEnumerator<T, TResult>
        where TNext : IPushEnumerator<T, TResult>, allows ref struct
    {
        internal TNext _next;

        public bool ProcessNext(T input) => _next.ProcessNext(input);

        public TResult GetResult() => _next.GetResult();

        public void Dispose() => _next.Dispose();
    }

    private readonly ref struct PushFiller<TResult, TNext, TFiller> : IPushFiller<Push<TResult, TNext>>
        where TNext : IPushEnumerator<T, TResult>, allows ref struct
        where TFiller : IPushFiller<TNext>, allows ref struct
    {
        private readonly ref readonly ErasedRef _above;

        public PushFiller(in TFiller above) => _above = ref Erase.Ref(in above);

        public void Fill(ref Push<TResult, TNext> target) => Erase.Deref<TFiller>(in _above).Fill(ref target._next);
    }

    internal override TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder)
    {
        ++log.CreateViaPull;
        return source.CreateViaPull<TResult, PullBuilder<TResult, TBuilder>>(new PullBuilder<TResult, TBuilder>(in builder));
    }

    internal struct Pull<TEnumerator> : IPullEnumerator<T>
        where TEnumerator : struct, IPullEnumerator<T>
    {
        internal TEnumerator _source;

        public void Start() => _source.Start();

        public bool MoveNext() => _source.MoveNext();

        public T Current => _source.Current;

        public void Dispose() => _source.Dispose();
    }

    private readonly ref struct PullFiller<TEnumerator, TFiller> : IPullFiller<Pull<TEnumerator>>
        where TEnumerator : struct, IPullEnumerator<T>
        where TFiller : IPullFiller<TEnumerator>, allows ref struct
    {
        private readonly ref readonly ErasedRef _below;

        public PullFiller(in TFiller below) => _below = ref Erase.Ref(in below);

        public void Fill(ref Pull<TEnumerator> target) => Erase.Deref<TFiller>(in _below).Fill(ref target._source);
    }

    private readonly ref struct PullBuilder<TResult, TBuilder> : IPullBuilder<PullBuilder<TResult, TBuilder>, T, TResult>
        where TBuilder : IPullBuilder<TBuilder, T, TResult>, allows ref struct
    {
        private readonly ref readonly ErasedRef _above;

        public PullBuilder(in TBuilder above) => _above = ref Erase.Ref(in above);

        public static TResult Build<TEnumerator, TFiller>(in PullBuilder<TResult, TBuilder> self, in TFiller filler)
            where TEnumerator : struct, IPullEnumerator<T>
            where TFiller : IPullFiller<TEnumerator>, allows ref struct
            => TBuilder.Build<Pull<TEnumerator>, PullFiller<TEnumerator, TFiller>>(in Erase.Deref<TBuilder>(in self._above), new PullFiller<TEnumerator, TFiller>(in filler));
    }
}

// an aggregator collecting what reaches it, stopping after `Limit` elements and running `OnItem` on each, built in
// place through Construct
ref struct TestCollect<T> : IPushEnumerator<T, T[]>, IConstruct<TestCollect<T>, TestCollect<T>.Args>
{
    internal readonly record struct Args(Log Log, int Limit, Action<T>? OnItem);

    private List<T> _items;
    private Log _log;
    private int _limit;
    private Action<T>? _onItem;

    public static void Construct(ref TestCollect<T> target, in Args args)
    {
        target._items = [];
        target._log = args.Log;
        target._limit = args.Limit;
        target._onItem = args.OnItem;
    }

    public bool ProcessNext(T input)
    {
        _onItem?.Invoke(input);
        _items.Add(input);
        return _items.Count < _limit;
    }

    public T[] GetResult() => _items.ToArray();

    public void Dispose() => ++_log.AggregatorDisposed;

    public static T[] Run(EnumerableNode<T> node, Log log, int limit = int.MaxValue, Action<T>? onItem = null) =>
        node.CreateViaPush<T[], TestCollect<T>, Construct<TestCollect<T>, Args>>(new Construct<TestCollect<T>, Args>(new Args(log, limit, onItem)));
}

// an IEnumerable<T> that is not a list or an array, recording what its enumerators are asked to do
sealed class TrackingEnumerable<T>(T[] items, int throwAt = -1, int failedOpens = 0) : IEnumerable<T>
{
    public int GetEnumeratorCalls;
    public int Disposed;

    public IEnumerator<T> GetEnumerator()
    {
        if (++GetEnumeratorCalls <= failedOpens)
            throw new TestException();
        return Iterate();
    }

    private IEnumerator<T> Iterate()
    {
        try
        {
            for (var i = 0; i < items.Length; ++i)
            {
                if (i == throwAt)
                    throw new TestException();
                yield return items[i];
            }
        }
        finally
        {
            ++Disposed;
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

sealed class TestException : Exception;
