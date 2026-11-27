namespace Cistern.SystemLinq;

using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return new Nodes.Select.Node<TSource, TResult>(EnumerableNode.From(source), selector);
    }

    public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return new Nodes.SelectIdx.Node<TSource, TResult>(EnumerableNode.From(source), selector);
    }
}
