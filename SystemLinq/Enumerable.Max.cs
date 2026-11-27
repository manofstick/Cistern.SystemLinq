﻿namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Nodes;
using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static int Max(this IEnumerable<int> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<int, Greatest, Extremum<int, Greatest>>(EnumerableNode.From(source));
    }

    public static int? Max(this IEnumerable<int?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<int?, int?, ExtremumNullable<int, Greatest>>(EnumerableNode.From(source));
    }

    public static long Max(this IEnumerable<long> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<long, Greatest, Extremum<long, Greatest>>(EnumerableNode.From(source));
    }

    public static long? Max(this IEnumerable<long?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<long?, long?, ExtremumNullable<long, Greatest>>(EnumerableNode.From(source));
    }

    public static float Max(this IEnumerable<float> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<float, Greatest, MaxFloat<float>>(EnumerableNode.From(source));
    }

    public static float? Max(this IEnumerable<float?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<float?, float?, MaxFloatNullable<float>>(EnumerableNode.From(source));
    }

    public static double Max(this IEnumerable<double> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<double, Greatest, MaxFloat<double>>(EnumerableNode.From(source));
    }

    public static double? Max(this IEnumerable<double?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<double?, double?, MaxFloatNullable<double>>(EnumerableNode.From(source));
    }

    public static decimal Max(this IEnumerable<decimal> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<decimal, Greatest, Extremum<decimal, Greatest>>(EnumerableNode.From(source));
    }

    public static decimal? Max(this IEnumerable<decimal?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<decimal?, decimal?, ExtremumNullable<decimal, Greatest>>(EnumerableNode.From(source));
    }

    public static int Max<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<int, Greatest, Extremum<int, Greatest>>(new Select.Node<TSource, int>(EnumerableNode.From(source), selector));
    }

    public static int? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<int?, int?, ExtremumNullable<int, Greatest>>(new Select.Node<TSource, int?>(EnumerableNode.From(source), selector));
    }

    public static long Max<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<long, Greatest, Extremum<long, Greatest>>(new Select.Node<TSource, long>(EnumerableNode.From(source), selector));
    }

    public static long? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<long?, long?, ExtremumNullable<long, Greatest>>(new Select.Node<TSource, long?>(EnumerableNode.From(source), selector));
    }

    public static float Max<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<float, Greatest, MaxFloat<float>>(new Select.Node<TSource, float>(EnumerableNode.From(source), selector));
    }

    public static float? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<float?, float?, MaxFloatNullable<float>>(new Select.Node<TSource, float?>(EnumerableNode.From(source), selector));
    }

    public static double Max<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<double, Greatest, MaxFloat<double>>(new Select.Node<TSource, double>(EnumerableNode.From(source), selector));
    }

    public static double? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<double?, double?, MaxFloatNullable<double>>(new Select.Node<TSource, double?>(EnumerableNode.From(source), selector));
    }

    public static decimal Max<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<decimal, Greatest, Extremum<decimal, Greatest>>(new Select.Node<TSource, decimal>(EnumerableNode.From(source), selector));
    }

    public static decimal? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<decimal?, decimal?, ExtremumNullable<decimal, Greatest>>(new Select.Node<TSource, decimal?>(EnumerableNode.From(source), selector));
    }

    public static TSource? Max<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<TSource, Greatest>(EnumerableNode.From(source), null);
    }

    public static TSource? Max<TSource>(this IEnumerable<TSource> source, IComparer<TSource>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Extremum<TSource, Greatest>(EnumerableNode.From(source), comparer);
    }

    public static TResult? Max<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Extremum<TResult, Greatest>(new Select.Node<TSource, TResult>(EnumerableNode.From(source), selector), null);
    }
}
