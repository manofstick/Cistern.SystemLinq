﻿namespace Cistern.SystemLinq;

using Cistern.SystemLinq.Aggregation;
using Cistern.SystemLinq.Nodes;
using System;
using System.Collections.Generic;

public static partial class Enumerable
{
    public static double Average(this IEnumerable<int> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Average<int, long, double>(EnumerableNode.From(source));
    }

    public static double Average(this IEnumerable<long> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Average<long, long, double>(EnumerableNode.From(source));
    }

    public static float Average(this IEnumerable<float> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return (float)EnumerableNode.Average<float, double, double>(EnumerableNode.From(source));
    }

    public static double Average(this IEnumerable<double> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Average<double, double, double>(EnumerableNode.From(source));
    }

    public static decimal Average(this IEnumerable<decimal> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Average<decimal, decimal, decimal>(EnumerableNode.From(source));
    }

    public static double? Average(this IEnumerable<int?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<int?, double?, AverageNullable<int, long, double>>(EnumerableNode.From(source));
    }

    public static double? Average(this IEnumerable<long?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<long?, double?, AverageNullable<long, long, double>>(EnumerableNode.From(source));
    }

    public static float? Average(this IEnumerable<float?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            EnumerableNode.Push<float?, double?, AverageNullable<float, double, double>>(EnumerableNode.From(source)) is double result
                ? (float)result
                : null;
    }

    public static double? Average(this IEnumerable<double?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<double?, double?, AverageNullable<double, double, double>>(EnumerableNode.From(source));
    }

    public static decimal? Average(this IEnumerable<decimal?> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return EnumerableNode.Push<decimal?, decimal?, AverageNullable<decimal, decimal, decimal>>(EnumerableNode.From(source));
    }

    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Average<int, long, double>(new Select.Node<TSource, int>(EnumerableNode.From(source), selector));
    }

    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Average<long, long, double>(new Select.Node<TSource, long>(EnumerableNode.From(source), selector));
    }

    public static float Average<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return (float)EnumerableNode.Average<float, double, double>(new Select.Node<TSource, float>(EnumerableNode.From(source), selector));
    }

    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Average<double, double, double>(new Select.Node<TSource, double>(EnumerableNode.From(source), selector));
    }

    public static decimal Average<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Average<decimal, decimal, decimal>(new Select.Node<TSource, decimal>(EnumerableNode.From(source), selector));
    }

    public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<int?, double?, AverageNullable<int, long, double>>(new Select.Node<TSource, int?>(EnumerableNode.From(source), selector));
    }

    public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<long?, double?, AverageNullable<long, long, double>>(new Select.Node<TSource, long?>(EnumerableNode.From(source), selector));
    }

    public static float? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return
            EnumerableNode.Push<float?, double?, AverageNullable<float, double, double>>(new Select.Node<TSource, float?>(EnumerableNode.From(source), selector)) is double result
                ? (float)result
                : null;
    }

    public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<double?, double?, AverageNullable<double, double, double>>(new Select.Node<TSource, double?>(EnumerableNode.From(source), selector));
    }

    public static decimal? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return EnumerableNode.Push<decimal?, decimal?, AverageNullable<decimal, decimal, decimal>>(new Select.Node<TSource, decimal?>(EnumerableNode.From(source), selector));
    }
}
