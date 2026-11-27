namespace Cistern.SystemLinq.Containers;

using Cistern.SystemLinq.Chain;
using System;

internal sealed class ArrayNode<T>(T[] array) : SystemLinq.EnumerableNode<T>
{
    private readonly T[] _array = array;

    internal override bool TryGetSize(out int size)
    {
        size = _array.Length;
        return true;
    }

    internal override bool TryGetSpanAndFilter(out ReadOnlySpan<T> span, out Delegate? filter)
    {
        filter = default;
        span = _array;
        return true;
    }

    internal override TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
    {
        TPush chain = default!;
        filler.Fill(ref chain);
        try
        {
            var array = _array;
            for (var i = 0; i < array.Length; ++i)
            {
                if (!chain.ProcessNext(array[i]))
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
        TBuilder.Build<Pull, PullFiller>(in builder, new PullFiller(_array));

    // the element is read from the array, not held: the chain is on the heap, so holding a reference would cost a write
    // barrier per element
    internal struct Pull : IPullEnumerator<T>
    {
        internal T[] _array;

        // -1 before the first element; -2 after the last and after Dispose, so MoveNext's next index (-1) fails its test.
        // Current's own test of a negative index costs nothing in a loop: the JIT folds it into MoveNext's
        private int _index;

        public static bool IsTrivial => true;

        public void Start() => _index = -1;

        public bool MoveNext()
        {
            var index = _index + 1;
            if ((uint)index < (uint)_array.Length)
            {
                _index = index;
                return true;
            }

            _index = -2;
            return false;
        }

        public T Current => _index < 0 ? default! : _array[_index];

        public void Dispose() => _index = -2;
    }

    private readonly ref struct PullFiller(T[] array) : IPullFiller<Pull>
    {
        public void Fill(ref Pull target) => target._array = array;
    }
}
