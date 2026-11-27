namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Chain;
using Cistern.SystemLinq.Nodes;
using System;
using System.Collections.Generic;
using System.Numerics;

public static partial class Enumerable
{
    public static int Sum(this IEnumerable<int> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSum<int, int>(EnumerableNode.From(source));
    }

    public static long Sum(this IEnumerable<long> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSum<long, long>(EnumerableNode.From(source));
    }

    public static float Sum(this IEnumerable<float> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return (float)PushSum<float, double>(EnumerableNode.From(source));
    }

    public static double Sum(this IEnumerable<double> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSum<double, double>(EnumerableNode.From(source));
    }

    public static decimal Sum(this IEnumerable<decimal> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSum<decimal, decimal>(EnumerableNode.From(source));
    }

    public static int? Sum(this IEnumerable<int?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSumNullable<int, int>(EnumerableNode.From(source));
    }

    public static long? Sum(this IEnumerable<long?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSumNullable<long, long>(EnumerableNode.From(source));
    }

    public static float? Sum(this IEnumerable<float?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSumNullable<float, double>(EnumerableNode.From(source));
    }

    public static double? Sum(this IEnumerable<double?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSumNullable<double, double>(EnumerableNode.From(source));
    }

    public static decimal? Sum(this IEnumerable<decimal?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return PushSumNullable<decimal, decimal>(EnumerableNode.From(source));
    }

    public static int Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSum<int, int>(new Select.Node<TSource, int>(EnumerableNode.From(source), selector));
    }

    public static long Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSum<long, long>(new Select.Node<TSource, long>(EnumerableNode.From(source), selector));
    }

    public static float Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return (float)PushSum<float, double>(new Select.Node<TSource, float>(EnumerableNode.From(source), selector));
    }

    public static double Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSum<double, double>(new Select.Node<TSource, double>(EnumerableNode.From(source), selector));
    }

    public static decimal Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSum<decimal, decimal>(new Select.Node<TSource, decimal>(EnumerableNode.From(source), selector));
    }

    public static int? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSumNullable<int, int>(new Select.Node<TSource, int?>(EnumerableNode.From(source), selector));
    }

    public static long? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSumNullable<long, long>(new Select.Node<TSource, long?>(EnumerableNode.From(source), selector));
    }

    public static float? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSumNullable<float, double>(new Select.Node<TSource, float?>(EnumerableNode.From(source), selector));
    }

    public static double? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSumNullable<double, double>(new Select.Node<TSource, double?>(EnumerableNode.From(source), selector));
    }

    public static decimal? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return PushSumNullable<decimal, decimal>(new Select.Node<TSource, decimal?>(EnumerableNode.From(source), selector));
    }

    private static TAccumulator PushSum<T, TAccumulator>(EnumerableNode<T> node)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
        => EnumerableNode.Sum<T, TAccumulator>(node);

    private static T PushSumNullable<T, TAccumulator>(EnumerableNode<T?> node)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
        => T.CreateTruncating(EnumerableNode.Push<T?, TAccumulator, SumNullable<T, TAccumulator>>(node));
}
