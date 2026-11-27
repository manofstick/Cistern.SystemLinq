namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System;
using System.Diagnostics.CodeAnalysis;

// the size is the source's TryGetSize, a promise of exactly that many elements: any other number is a bug in the node
// that answered it
internal ref struct ToSizedArray<T> : IPushEnumerator<T, T[]>, IConstruct<ToSizedArray<T>, int>
{
    private T[] _array;
    private int _index;

    // every slot is written before the array is returned
    public static void Construct(ref ToSizedArray<T> target, in int size) =>
        target._array = size == 0 ? [] : GC.AllocateUninitializedArray<T>(size);

    public bool ProcessNext(T input)
    {
        var array = _array;
        var index = _index;
        if ((uint)index >= (uint)array.Length)
            SizeMismatch();

        array[index] = input;
        _index = index + 1;
        return true;
    }

    public T[] GetResult()
    {
        if (_index != _array.Length)
            SizeMismatch();

        return _array;
    }

    public void Dispose() { }

    [DoesNotReturn]
    private static void SizeMismatch() =>
        throw new InvalidOperationException("The source delivered a different number of elements from the size it gave.");
}
