namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// an empty result is the shared empty array
internal ref struct ToArray<T> : IPushEnumerator<T, T[]>, IConstruct<ToArray<T>>
{
    private SegmentedArrayBuilder<T>.ScratchBuffer _scratch;
    private SegmentedArrayBuilder<T> _builder;

    // the builder's first segment is _scratch, so the aggregator must not be copied once constructed: it is built in
    // its slot in the chain and only ever passed by ref from there
    public static void Construct(ref ToArray<T> target)
    {
        Span<T> scratch = target._scratch;
        target._builder = new(MemoryMarshal.CreateSpan(ref MemoryMarshal.GetReference(scratch), scratch.Length));
    }

    public bool ProcessNext(T input)
    {
        _builder.Add(input);
        return true;
    }

    public T[] GetResult() => _builder.ToArray();

    public void Dispose() => _builder.Dispose();
}
