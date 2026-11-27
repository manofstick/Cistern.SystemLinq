namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System.Numerics;

// checked addition into TAccumulator, as System.Linq's Sum adds (float accumulates in double)
internal ref struct Sum<T, TAccumulator> : IPushEnumerator<T, TAccumulator>, IConstruct<Sum<T, TAccumulator>>
    where T : struct, INumber<T>
    where TAccumulator : struct, INumber<TAccumulator>
{
    private TAccumulator _sum;

    public static void Construct(ref Sum<T, TAccumulator> target) => target._sum = TAccumulator.Zero;

    public bool ProcessNext(T input)
    {
        _sum = checked(_sum + TAccumulator.CreateChecked(input));
        return true;
    }

    public TAccumulator GetResult() => _sum;

    public void Dispose() { }
}

// as Sum, skipping nulls
internal ref struct SumNullable<T, TAccumulator> : IPushEnumerator<T?, TAccumulator>, IConstruct<SumNullable<T, TAccumulator>>
    where T : struct, INumber<T>
    where TAccumulator : struct, INumber<TAccumulator>
{
    private TAccumulator _sum;

    public static void Construct(ref SumNullable<T, TAccumulator> target) => target._sum = TAccumulator.Zero;

    public bool ProcessNext(T? input)
    {
        if (input.HasValue)
            _sum = checked(_sum + TAccumulator.CreateChecked(input.GetValueOrDefault()));
        return true;
    }

    public TAccumulator GetResult() => _sum;

    public void Dispose() { }
}
