namespace Cistern.SystemLinq.Maths;

using System;
using System.Numerics;
using System.Runtime.InteropServices;

// Cistern.ValueLinq's Maths/SIMD.cs, held to System.Linq's results (ValueLinq's SIMDOptions.OnlyIfSame, the one mode a
// System.Linq signature leaves). Sum and Average take System.Linq's loops (dotnet/runtime,
// src/libraries/System.Linq/src/System/Linq/Sum.cs at commit 83f1a5d0678f616f35f5c97de3a6f63d88d9ae74 and Average.cs at
// commit 3d39be4fb0ea65746959ed2298414d0ee63a8e7b) and their thresholds; Min and Max over an integer span hand it to
// MemoryExtensions, as System.Linq's do. Every method takes the whole span of a run
internal static class SIMD
{
    private static void ThrowOverflow() => throw new OverflowException();

    private static bool UseVectors<T>(int length)
        where T : struct
        =>
            Vector.IsHardwareAccelerated
            && Vector<T>.IsSupported
            && length >= Vector<T>.Count;

    /// <summary>
    /// Hacker's Delight p26: a signed addition overflowed when both operands carry the sign the result lacks, so the sign
    /// bit of the returned lanes is set where it did.
    /// </summary>
    private static Vector<TAccumulator> OverflowBits<TAccumulator>(Vector<TAccumulator> lhs, Vector<TAccumulator> rhs, Vector<TAccumulator> result)
        where TAccumulator : struct
        =>
            Vector.BitwiseAnd(Vector.Xor(result, lhs), Vector.Xor(result, rhs));

    // an integer sum vectorises only where System.Linq's does: a signed sum of its own type, and an int sum into long
    // (Average); floating point and decimal are added in order, as rounding depends on it
    internal static TAccumulator Sum<T, TAccumulator>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
    {
        if (Number<TAccumulator>.IsIntegral)
        {
            if (typeof(T) == typeof(TAccumulator)
                && Number<TAccumulator>.IsSigned)
            {
                return SumSignedIntegers(MemoryMarshal.Cast<T, TAccumulator>(source));
            }

            if (typeof(T) == typeof(int)
                && typeof(TAccumulator) == typeof(long))
            {
                return TAccumulator.CreateChecked(SumWidened(MemoryMarshal.Cast<T, int>(source)));
            }
        }

        return SumNoSimd<T, TAccumulator>(source);
    }

    private static TAccumulator SumNoSimd<T, TAccumulator>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
        where TAccumulator : struct, INumber<TAccumulator>
    {
        var sum = TAccumulator.Zero;
        foreach (var x in source)
            sum = checked(sum + TAccumulator.CreateChecked(x));

        return sum;
    }

    // System.Linq's SumSignedIntegersVectorized: four vectors a step, the overflow of every lane gathered and tested once
    // after the loop, from four vectors' length and where a vector holds more than two lanes
    private static T SumSignedIntegers<T>(ReadOnlySpan<T> span)
        where T : struct, INumber<T>
    {
        if (!Vector.IsHardwareAccelerated
            || !Vector<T>.IsSupported
            || Vector<T>.Count <= 2
            || span.Length < Vector<T>.Count * 4)
        {
            return SumNoSimd<T, T>(span);
        }

        var accumulator = Vector<T>.Zero;
        var overflowTracking = Vector<T>.Zero;

        // the accumulators alternate, so no step needs a move
        while (span.Length >= Vector<T>.Count * 4)
        {
            var data = new Vector<T>(span);
            var accumulator2 = accumulator + data;
            overflowTracking |= OverflowBits(accumulator, data, accumulator2);

            data = new Vector<T>(span.Slice(Vector<T>.Count));
            accumulator = accumulator2 + data;
            overflowTracking |= OverflowBits(accumulator2, data, accumulator);

            data = new Vector<T>(span.Slice(Vector<T>.Count * 2));
            accumulator2 = accumulator + data;
            overflowTracking |= OverflowBits(accumulator, data, accumulator2);

            data = new Vector<T>(span.Slice(Vector<T>.Count * 3));
            accumulator = accumulator2 + data;
            overflowTracking |= OverflowBits(accumulator2, data, accumulator);

            span = span.Slice(Vector<T>.Count * 4);
        }

        while (span.Length >= Vector<T>.Count)
        {
            var data = new Vector<T>(span);
            var accumulator2 = accumulator + data;
            overflowTracking |= OverflowBits(accumulator, data, accumulator2);
            accumulator = accumulator2;

            span = span.Slice(Vector<T>.Count);
        }

        if (Vector.LessThanAny(overflowTracking, Vector<T>.Zero))
            ThrowOverflow();

        var result = T.Zero;
        for (var lane = 0; lane < Vector<T>.Count; ++lane)
            result = checked(result + accumulator[lane]);

        foreach (var value in span)
            result = checked(result + value);

        return result;
    }

    // System.Linq's Average over int: widened, a lane sums at most 2^31 values below 2^31, so cannot overflow a long
    private static long SumWidened(ReadOnlySpan<int> span)
    {
        var sum = 0L;
        var i = 0;

        if (Vector.IsHardwareAccelerated
            && span.Length >= Vector<int>.Count)
        {
            var vectors = MemoryMarshal.Cast<int, Vector<int>>(span);
            var sums = Vector<long>.Zero;
            foreach (var data in vectors)
            {
                Vector.Widen(data, out var low, out var high);
                sums += low;
                sums += high;
            }

            sum += Vector.Sum(sums);
            i = vectors.Length * Vector<int>.Count;
        }

        for (; (uint)i < (uint)span.Length; ++i)
            sum += span[i];

        return sum;
    }

    // the span is not empty. An integer span goes to MemoryExtensions, as System.Linq's does; the rest keep the vector
    // loop, as MemoryExtensions compares float and double one at a time
    internal static T Min<T>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
        =>
            Number<T>.IsIntegral
                ? MemoryExtensions.Min(source)
                : MinVector(source);

    internal static T Max<T>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
        =>
            Number<T>.IsIntegral
                ? MemoryExtensions.Max(source)
                : MaxVector(source);

    // a NaN lane is the one value that does not equal itself; callers test IsIntegral themselves, so an integer loop
    // drops the call where the JIT declines to inline it
    private static bool IsNaNIn<T>(Vector<T> v, ref T result)
        where T : struct, INumber<T>
    {
        if (Vector.EqualsAll(v, v))
            return false;

        for (var i = 0; i < Vector<T>.Count; ++i)
        {
            if (T.IsNaN(v[i]))
            {
                result = v[i];
                break;
            }
        }
        return true;
    }

    // the lanes do not say which zero was seen first, where the loop in order keeps the first of two equal values: a
    // zero result is the span's first zero, -0.0 or +0.0
    private static T FirstZero<T>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
    {
        foreach (var value in source)
        {
            if (T.IsZero(value))
                return value;
        }

        return T.Zero;
    }

    private static T MinVector<T>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
    {
        var result = source[0];

        // NaN is the minimum of any sequence holding one
        if (T.IsNaN(result))
            return result;

        // read from index 0 rather than past the seed, so the loads keep the span's alignment, and finished with one
        // vector overlapping the last, both safe as the minimum of an element already seen is unchanged
        if (UseVectors<T>(source.Length))
        {
            var asVector = MemoryMarshal.Cast<T, Vector<T>>(source);
            var mins = new Vector<T>(result);
            foreach (var v in asVector)
            {
                if (!Number<T>.IsIntegral
                    && IsNaNIn(v, ref result))
                {
                    return result;
                }

                mins = Vector.Min(mins, v);
            }

            if (source.Length % Vector<T>.Count != 0)
            {
                var last = new Vector<T>(source[^Vector<T>.Count..]);
                if (!Number<T>.IsIntegral
                    && IsNaNIn(last, ref result))
                {
                    return result;
                }

                mins = Vector.Min(mins, last);
            }

            for (var i = 0; i < Vector<T>.Count; ++i)
            {
                var input = mins[i];
                if (input < result)
                    result = input;
            }

            return
                T.IsZero(result)
                    ? FirstZero(source)
                    : result;
        }

        for (var idx = 1; idx < source.Length; ++idx)
        {
            var input = source[idx];
            if (input < result)
                result = input;
            else if (T.IsNaN(input))
                return input;
        }

        return result;
    }

    private static T MaxVector<T>(ReadOnlySpan<T> source)
        where T : struct, INumber<T>
    {
        var idx = 1;
        var result = source[0];

        // NaN sorts below every number, so it stands as the maximum only until a number arrives; all NaN, the last
        while (T.IsNaN(result)
            && idx < source.Length)
        {
            result = source[idx++];
        }

        // from index 0 and with an overlapping last vector, as Min; MaxNumber passes over the leading NaNs skipped above
        if (UseVectors<T>(source.Length))
        {
            var asVector = MemoryMarshal.Cast<T, Vector<T>>(source);
            var maxes = new Vector<T>(result);
            foreach (var v in asVector)
                maxes = Vector.MaxNumber(maxes, v); // MaxNumber keeps the lane that is a number when the other is NaN

            if (source.Length % Vector<T>.Count != 0)
                maxes = Vector.MaxNumber(maxes, new Vector<T>(source[^Vector<T>.Count..]));

            for (var i = 0; i < Vector<T>.Count; ++i)
            {
                var input = maxes[i];
                if (input > result)
                    result = input;
            }

            return
                T.IsZero(result)
                    ? FirstZero(source)
                    : result;
        }

        for (; idx < source.Length; ++idx)
        {
            var input = source[idx];
            if (input > result)
                result = input;
        }

        return result;
    }
}
