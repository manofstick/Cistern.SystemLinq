namespace Cistern.SystemLinq.Chain;

/// <summary>An aggregator built in its slot at the top of a push chain.</summary>
internal interface IConstruct<TSelf>
    where TSelf : allows ref struct
{
    static abstract void Construct(ref TSelf target);
}

internal readonly ref struct Construct<TPush> : IPushFiller<TPush>
    where TPush : IConstruct<TPush>, allows ref struct
{
    public void Fill(ref TPush target) => TPush.Construct(ref target);
}

/// <summary>An aggregator built in its slot at the top of a push chain from its arguments.</summary>
internal interface IConstruct<TSelf, TArgs>
    where TSelf : allows ref struct
{
    static abstract void Construct(ref TSelf target, in TArgs args);
}

internal readonly ref struct Construct<TPush, TArgs>(TArgs args) : IPushFiller<TPush>
    where TPush : IConstruct<TPush, TArgs>, allows ref struct
{
    private readonly TArgs _args = args;

    public void Fill(ref TPush target) => TPush.Construct(ref target, in _args);
}
