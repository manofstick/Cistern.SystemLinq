namespace Cistern.SystemLinq;

using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.ToList(EnumerableNode.From(source));
    }
}
