namespace Cistern.SystemLinq.Aggregation;

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// the result, of exactly count elements, and a span over them to write; every element is written before the result is
// returned. The result is an object, so a node's TryTo is not a generic method: its caller, which chose the allocator,
// casts it back
internal delegate object SpanAllocator<T>(int count, out Span<T> span);

internal static class SpanAllocators
{
    // an empty result is the shared empty array
    internal static object Array<T>(int count, out Span<T> span)
    {
        if (count == 0)
        {
            span = default;
            return System.Array.Empty<T>();
        }

        var array = GC.AllocateUninitializedArray<T>(count);
        span = array;
        return array;
    }

    internal static object List<T>(int count, out Span<T> span)
    {
        var list = new List<T>(count);
        CollectionsMarshal.SetCount(list, count);
        span = CollectionsMarshal.AsSpan(list);
        return list;
    }
}
