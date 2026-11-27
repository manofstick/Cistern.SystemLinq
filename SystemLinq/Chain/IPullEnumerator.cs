namespace Cistern.SystemLinq.Chain;

using System;

/// <summary>
/// One level of a pull chain. A plain struct, not a ref struct: the chain outlives the call that builds it, as the field
/// of an <see cref="Enumerator{T, TChain}"/>, which also owns what the caller sees of <c>Current</c> and when the chain is
/// disposed, or of a <see cref="SimpleEnumerator{T, TChain}"/> when the chain <see cref="IsTrivial"/>. <see cref="IDisposable.Dispose"/> is called exactly once, whether or not the chain ran to its end.
/// </summary>
/// <remarks>
/// <see cref="Start"/> is called before the first <see cref="MoveNext"/>, from inside the caller's first <c>MoveNext</c>,
/// as System.Linq's iterators open their source, and again by the next only if it threw; it is where a container opens
/// its source, so its <c>MoveNext</c> has no first-call test. A chain disposed without being moved was never started.
/// </remarks>
internal interface IPullEnumerator<T> : IDisposable
{
    /// <summary>
    /// True when the chain keeps System.Linq's lifecycle by itself, so it needs no state in its host: <see cref="Start"/>
    /// may run as the chain is built, <see cref="IDisposable.Dispose"/> need not run when the chain reaches its end and
    /// may run more than once, <see cref="MoveNext"/> answers false after the end and after <c>Dispose</c>, and
    /// <see cref="Current"/> is default before the first element, after the last and after <c>Dispose</c>.
    /// </summary>
    /// <remarks>
    /// A container says so when its lifecycle folds into the test its <c>MoveNext</c> already makes (an array's index);
    /// an operator's level is so when its source is, and resets what it holds at the end and in <c>Release</c>.
    /// </remarks>
    static virtual bool IsTrivial => false;

    void Start();

    bool MoveNext();

    T Current { get; }
}
