namespace Cistern.SystemLinq.Chain;

using System;

/// <summary>
/// One level of a push chain: an operator's forwarder, or the aggregator at its top. Filled in place by its
/// <see cref="IPushFiller{TPush}"/>; then elements go in until the source ends or <see cref="ProcessNext"/> answers
/// false, and nothing more after a false; then <see cref="GetResult"/>, at most once, only after a run that did not
/// throw; and <see cref="IDisposable.Dispose"/> exactly once, last, on every path.
/// </summary>
/// <remarks>
/// The result type is the chain's, fixed by the aggregator at its top, so <see cref="GetResult"/> is not generic: a
/// generic method called on a shared generic struct is an indirect call through the method dictionary, which takes the
/// chain's address and keeps it in memory for the whole run, its loop included. This favours the patched runtime, the
/// target; on the stock one a reference result makes every forwarder shared code (see PLAN.md).
/// </remarks>
internal interface IPushEnumerator<T, TResult> : IDisposable
{
    bool ProcessNext(T input);

    TResult GetResult();
}
