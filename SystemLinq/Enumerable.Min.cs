﻿namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Nodes;
using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static int Min(this IEnumerable<int> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<int, Least, Extremum<int, Least>>(EnumerableNode.From(source));
    }

    public static int? Min(this IEnumerable<int?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<int?, int?, ExtremumNullable<int, Least>>(EnumerableNode.From(source));
    }

    public static long Min(this IEnumerable<long> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<long, Least, Extremum<long, Least>>(EnumerableNode.From(source));
    }

    public static long? Min(this IEnumerable<long?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<long?, long?, ExtremumNullable<long, Least>>(EnumerableNode.From(source));
    }

    public static float Min(this IEnumerable<float> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<float, Least, MinFloat<float>>(EnumerableNode.From(source));
    }

    public static float? Min(this IEnumerable<float?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<float?, float?, MinFloatNullable<float>>(EnumerableNode.From(source));
    }

    public static double Min(this IEnumerable<double> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<double, Least, MinFloat<double>>(EnumerableNode.From(source));
    }

    public static double? Min(this IEnumerable<double?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<double?, double?, MinFloatNullable<double>>(EnumerableNode.From(source));
    }

    public static decimal Min(this IEnumerable<decimal> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<decimal, Least, Extremum<decimal, Least>>(EnumerableNode.From(source));
    }

    public static decimal? Min(this IEnumerable<decimal?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<decimal?, decimal?, ExtremumNullable<decimal, Least>>(EnumerableNode.From(source));
    }

    public static int Min<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<int, Least, Extremum<int, Least>>(new Select.Node<TSource, int>(EnumerableNode.From(source), selector));
    }

    public static int? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<int?, int?, ExtremumNullable<int, Least>>(new Select.Node<TSource, int?>(EnumerableNode.From(source), selector));
    }

    public static long Min<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<long, Least, Extremum<long, Least>>(new Select.Node<TSource, long>(EnumerableNode.From(source), selector));
    }

    public static long? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<long?, long?, ExtremumNullable<long, Least>>(new Select.Node<TSource, long?>(EnumerableNode.From(source), selector));
    }

    public static float Min<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<float, Least, MinFloat<float>>(new Select.Node<TSource, float>(EnumerableNode.From(source), selector));
    }

    public static float? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<float?, float?, MinFloatNullable<float>>(new Select.Node<TSource, float?>(EnumerableNode.From(source), selector));
    }

    public static double Min<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<double, Least, MinFloat<double>>(new Select.Node<TSource, double>(EnumerableNode.From(source), selector));
    }

    public static double? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<double?, double?, MinFloatNullable<double>>(new Select.Node<TSource, double?>(EnumerableNode.From(source), selector));
    }

    public static decimal Min<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<decimal, Least, Extremum<decimal, Least>>(new Select.Node<TSource, decimal>(EnumerableNode.From(source), selector));
    }

    public static decimal? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<decimal?, decimal?, ExtremumNullable<decimal, Least>>(new Select.Node<TSource, decimal?>(EnumerableNode.From(source), selector));
    }

    public static TSource? Min<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<TSource, Least>(EnumerableNode.From(source), null);
    }

    public static TSource? Min<TSource>(this IEnumerable<TSource> source, IComparer<TSource>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<TSource, Least>(EnumerableNode.From(source), comparer);
    }

    public static TResult? Min<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<TResult, Least>(new Select.Node<TSource, TResult>(EnumerableNode.From(source), selector), null);
    }
}
