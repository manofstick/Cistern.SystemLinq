namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System.Numerics;

// checked addition into TAccumulator, as System.Linq's Average adds (int into long, float into double), the quotient
// taken in TResult; an empty source throws. The sum starts at -0, which added to any value gives that value exactly, as
// System.Linq's enumerator path starts at the first element: a lone -0.0 keeps its sign
internal ref struct Average<T, TAccumulator, TResult> : IPushEnumerator<T, TResult>, IConstruct<Average<T, TAccumulator, TResult>>
    where T : struct, INumber<T>
    where TAccumulator : struct, INumber<TAccumulator>
    where TResult : struct, INumber<TResult>
{
    private TAccumulator _sum;
    private long _count;

    public static void Construct(ref Average<T, TAccumulator, TResult> target)
    {
        target._sum = -TAccumulator.Zero;
        target._count = 0;
    }

    public bool ProcessNext(T input)
    {
        _sum = checked(_sum + TAccumulator.CreateChecked(input));
        ++_count;
        return true;
    }

    public TResult GetResult()
    {
        if (_count == 0)
            ThrowHelper.ThrowNoElementsException();

        return TResult.CreateChecked(_sum) / TResult.CreateChecked(_count);
    }

    public void Dispose() { }
}

// as Average, skipping nulls; no value at all is null
internal ref struct AverageNullable<T, TAccumulator, TResult> : IPushEnumerator<T?, TResult?>, IConstruct<AverageNullable<T, TAccumulator, TResult>>
    where T : struct, INumber<T>
    where TAccumulator : struct, INumber<TAccumulator>
    where TResult : struct, INumber<TResult>
{
    private TAccumulator _sum;
    private long _count;

    public static void Construct(ref AverageNullable<T, TAccumulator, TResult> target)
    {
        target._sum = -TAccumulator.Zero;
        target._count = 0;
    }

    public bool ProcessNext(T? input)
    {
        if (input.HasValue)
        {
            _sum = checked(_sum + TAccumulator.CreateChecked(input.GetValueOrDefault()));
            ++_count;
        }
        return true;
    }

    public TResult? GetResult() =>
        _count == 0
            ? null
            : TResult.CreateChecked(_sum) / TResult.CreateChecked(_count);

    public void Dispose() { }
}
