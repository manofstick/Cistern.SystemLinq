namespace Cistern.SystemLinq.Chain;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>
/// The one heap object of a pull: holds the whole chain as its field, filled in place by <see cref="EnumeratorBuilder{T}"/>.
/// Behaves as System.Linq's iterators do: the chain is disposed as soon as <see cref="MoveNext"/> answers false, or by
/// <see cref="Dispose"/>, once; <see cref="Current"/> is default before the first element and after the last.
/// </summary>
/// <remarks>
/// <see cref="Current"/> is read from the chain rather than copied out of it on each <see cref="MoveNext"/>: the chain is
/// on the heap, so a copy of a reference would cost a write barrier per element.
/// </remarks>
internal sealed class Enumerator<T, TChain> : IEnumerator<T>
    where TChain : struct, IPullEnumerator<T>
{
    private enum State : byte { Starting, Running, Finishing, Finished }

    internal TChain _chain;
    private State _state;

    public T Current => _state == State.Running ? _chain.Current : default!;

    object? IEnumerator.Current => Current;

    // the chain's levels are inlined here, so starting and finishing are kept out of the body
    public bool MoveNext()
    {
        if (_state == State.Running)
        {
            if (_chain.MoveNext())
                return true;

            _state = State.Finishing;
        }

        return MoveNextUncommon();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool MoveNextUncommon()
    {
        if (_state == State.Starting)
        {
            // running only once started, so a source that throws on opening is opened again by the next MoveNext
            _chain.Start();
            _state = State.Running;
            return MoveNext();
        }

        if (_state == State.Finishing)
            Finish();

        return false;
    }

    public void Dispose()
    {
        if (_state != State.Finished)
            Finish();
    }

    public void Reset() => throw new NotSupportedException();

    // finished before the chain is disposed, so a Dispose that throws is not run again
    private void Finish()
    {
        _state = State.Finished;
        _chain.Dispose();
    }
}

/// <summary>
/// The host of a chain that keeps System.Linq's lifecycle by itself (<see cref="IPullEnumerator{T}.IsTrivial"/>): the
/// chain only, started as it is built, with no state to test on each <see cref="MoveNext"/> or read of
/// <see cref="Current"/>.
/// </summary>
internal sealed class SimpleEnumerator<T, TChain> : IEnumerator<T>
    where TChain : struct, IPullEnumerator<T>
{
    internal TChain _chain;

    public T Current => _chain.Current;

    object? IEnumerator.Current => Current;

    // a branch, not `=> _chain.MoveNext()`: as an expression the JIT keeps the inlined result as a 0/1 value and tests it
    public bool MoveNext()
    {
        if (_chain.MoveNext())
            return true;

        return false;
    }

    public void Dispose() => _chain.Dispose();

    public void Reset() => throw new NotSupportedException();
}

internal readonly struct EnumeratorBuilder<T> : IPullBuilder<EnumeratorBuilder<T>, T, IEnumerator<T>>
{
    public static IEnumerator<T> Build<TEnumerator, TFiller>(in EnumeratorBuilder<T> self, in TFiller filler)
        where TEnumerator : struct, IPullEnumerator<T>
        where TFiller : IPullFiller<TEnumerator>, allows ref struct
    {
        if (TEnumerator.IsTrivial)
        {
            var simple = new SimpleEnumerator<T, TEnumerator>();
            filler.Fill(ref simple._chain);
            simple._chain.Start();
            return simple;
        }

        var enumerator = new Enumerator<T, TEnumerator>();
        filler.Fill(ref enumerator._chain);
        return enumerator;
    }
}
