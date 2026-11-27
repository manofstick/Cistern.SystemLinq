namespace Cistern.SystemLinq;

using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);

        return new Nodes.Where.Node<TSource>(EnumerableNode.From(source), predicate);
    }

    public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);

        return new Nodes.WhereIdx.Node<TSource>(EnumerableNode.From(source), predicate);
    }
}
