namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System.Collections.Generic;
using System.Numerics;

// which of Min and Max: whether a value replaces the one held, so of equal values the first is kept, as System.Linq keeps it
internal interface IExtremumDirection
{
    static abstract bool Replaces(int comparison);

    static abstract bool Replaces<T>(T x, T value)
        where T : INumber<T>;
}

internal readonly struct Least : IExtremumDirection
{
    public static bool Replaces(int comparison) => comparison < 0;

    public static bool Replaces<T>(T x, T value)
        where T : INumber<T>
        => x < value;
}

internal readonly struct Greatest : IExtremumDirection
{
    public static bool Replaces(int comparison) => comparison > 0;

    public static bool Replaces<T>(T x, T value)
        where T : INumber<T>
        => x > value;
}

// Min or Max of a type without NaN (int, long, decimal); an empty source throws
internal ref struct Extremum<T, TDirection> : IPushEnumerator<T, T>, IConstruct<Extremum<T, TDirection>>
    where T : struct, INumber<T>
    where TDirection : struct, IExtremumDirection
{
    private T _value;
    private bool _found;

    public static void Construct(ref Extremum<T, TDirection> target) => target._found = false;

    public bool ProcessNext(T input)
    {
        if (!_found)
        {
            _value = input;
            _found = true;
        }
        else if (TDirection.Replaces(input, _value))
        {
            _value = input;
        }
        return true;
    }

    public T GetResult()
    {
        if (!_found)
            ThrowHelper.ThrowNoElementsException();

        return _value;
    }

    public void Dispose() { }
}

// as Extremum, skipping nulls; no value at all is null
internal ref struct ExtremumNullable<T, TDirection> : IPushEnumerator<T?, T?>, IConstruct<ExtremumNullable<T, TDirection>>
    where T : struct, INumber<T>
    where TDirection : struct, IExtremumDirection
{
    private T? _value;

    public static void Construct(ref ExtremumNullable<T, TDirection> target) => target._value = default;

    public bool ProcessNext(T? input)
    {
        if (input.HasValue
            && (!_value.HasValue
                || TDirection.Replaces(input.GetValueOrDefault(), _value.GetValueOrDefault())))
        {
            _value = input;
        }
        return true;
    }

    public T? GetResult() => _value;

    public void Dispose() { }
}

// System.Linq's Min over float and double: NaN is less than every number, so the first NaN is the result and ends the
// run; an empty source throws
internal ref struct MinFloat<T> : IPushEnumerator<T, T>, IConstruct<MinFloat<T>>
    where T : struct, IFloatingPointIeee754<T>
{
    private T _value;
    private bool _found;

    public static void Construct(ref MinFloat<T> target) => target._found = false;

    public bool ProcessNext(T input)
    {
        if (!_found)
        {
            _value = input;
            _found = true;
            return !T.IsNaN(input);
        }

        if (input < _value)
        {
            _value = input;
        }
        else if (T.IsNaN(input))
        {
            _value = input;
            return false;
        }
        return true;
    }

    public T GetResult()
    {
        if (!_found)
            ThrowHelper.ThrowNoElementsException();

        return _value;
    }

    public void Dispose() { }
}

// as MinFloat, skipping nulls; no value at all is null
internal ref struct MinFloatNullable<T> : IPushEnumerator<T?, T?>, IConstruct<MinFloatNullable<T>>
    where T : struct, IFloatingPointIeee754<T>
{
    private T? _value;

    public static void Construct(ref MinFloatNullable<T> target) => target._value = default;

    public bool ProcessNext(T? input)
    {
        if (!input.HasValue)
            return true;

        var x = input.GetValueOrDefault();
        if (!_value.HasValue)
        {
            _value = input;
            return !T.IsNaN(x);
        }

        if (x < _value.GetValueOrDefault())
        {
            _value = input;
        }
        else if (T.IsNaN(x))
        {
            _value = input;
            return false;
        }
        return true;
    }

    public T? GetResult() => _value;

    public void Dispose() { }
}

// System.Linq's Max over float and double: NaN is less than every number, so it is held only until a number arrives,
// and a source of NaNs alone gives its last; an empty source throws
internal ref struct MaxFloat<T> : IPushEnumerator<T, T>, IConstruct<MaxFloat<T>>
    where T : struct, IFloatingPointIeee754<T>
{
    private T _value;
    private bool _found;

    public static void Construct(ref MaxFloat<T> target) => target._found = false;

    public bool ProcessNext(T input)
    {
        if (!_found)
        {
            _value = input;
            _found = true;
        }
        else if (input > _value
            || T.IsNaN(_value))
        {
            _value = input;
        }
        return true;
    }

    public T GetResult()
    {
        if (!_found)
            ThrowHelper.ThrowNoElementsException();

        return _value;
    }

    public void Dispose() { }
}

// as MaxFloat, skipping nulls; no value at all is null
internal ref struct MaxFloatNullable<T> : IPushEnumerator<T?, T?>, IConstruct<MaxFloatNullable<T>>
    where T : struct, IFloatingPointIeee754<T>
{
    private T? _value;

    public static void Construct(ref MaxFloatNullable<T> target) => target._value = default;

    public bool ProcessNext(T? input)
    {
        if (input.HasValue
            && (!_value.HasValue
                || input.GetValueOrDefault() > _value.GetValueOrDefault()
                || T.IsNaN(_value.GetValueOrDefault())))
        {
            _value = input;
        }
        return true;
    }

    public T? GetResult() => _value;

    public void Dispose() { }
}

// Min or Max by a comparer, Comparer<T>.Default where none is given, as System.Linq's generic forms: where T admits
// null (a reference type or a Nullable<>), nulls are skipped and no value at all is null; otherwise an empty source throws
internal ref struct ExtremumComparer<T, TDirection> : IPushEnumerator<T, T?>, IConstruct<ExtremumComparer<T, TDirection>, IComparer<T>?>
    where TDirection : struct, IExtremumDirection
{
    private IComparer<T>? _comparer;
    private T? _value;
    private bool _found;

    public static void Construct(ref ExtremumComparer<T, TDirection> target, in IComparer<T>? comparer)
    {
        target._comparer =
            comparer == Comparer<T>.Default
                ? null
                : comparer;
        target._value = default;
        target._found = false;
    }

    public bool ProcessNext(T input)
    {
        if (default(T) is null
            && input is null)
        {
            return true;
        }

        if (!_found)
        {
            _value = input;
            _found = true;
        }
        else
        {
            var comparison =
                _comparer is null
                    ? Comparer<T>.Default.Compare(input, _value)
                    : _comparer.Compare(input, _value);

            if (TDirection.Replaces(comparison))
                _value = input;
        }
        return true;
    }

    public T? GetResult()
    {
        if (!_found
            && default(T) is not null)
        {
            ThrowHelper.ThrowNoElementsException();
        }

        return _value;
    }

    public void Dispose() { }
}
