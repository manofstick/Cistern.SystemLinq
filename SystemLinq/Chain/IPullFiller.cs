namespace Cistern.SystemLinq.Chain;

/// <summary>
/// Fills one level of a pull chain in place, once the chain's storage exists: writes its own fields and fills the level
/// below through the filler below.
/// </summary>
internal interface IPullFiller<TEnumerator>
    where TEnumerator : struct
{
    void Fill(ref TEnumerator target);
}
