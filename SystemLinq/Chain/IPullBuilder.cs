namespace Cistern.SystemLinq.Chain;

/// <summary>
/// What a pull hands its source: given the enumerator type below and the filler for it, wraps it in its own and hands
/// both to the builder above.
/// </summary>
/// <remarks>
/// Static, taking the builder by <c>in</c>: as an instance method called on a type parameter that allows ref struct,
/// the receiver counts as a mutable ref, and passing it a ref struct filler that refers to the caller's parameters breaks
/// the method-arguments-must-match rule (CS8350, CS9077), which an <c>in</c> argument is exempt from.
/// </remarks>
internal interface IPullBuilder<TSelf, T, TResult>
    where TSelf : IPullBuilder<TSelf, T, TResult>, allows ref struct
{
    static abstract TResult Build<TEnumerator, TFiller>(in TSelf self, in TFiller filler)
        where TEnumerator : struct, IPullEnumerator<T>
        where TFiller : IPullFiller<TEnumerator>, allows ref struct;
}
