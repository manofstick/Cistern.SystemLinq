namespace Cistern.SystemLinq.Chain;

/// <summary>
/// What a push hands its source in place of a built chain: each level writes its own fields in the chain's storage and
/// fills its downstream through the filler above, so no level is built elsewhere and copied in.
/// </summary>
internal interface IPushFiller<TPush>
    where TPush : allows ref struct
{
    void Fill(ref TPush target);
}
