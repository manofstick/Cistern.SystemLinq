namespace Cistern.SystemLinq;

using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.ToArray(EnumerableNode.From(source));
    }
}
