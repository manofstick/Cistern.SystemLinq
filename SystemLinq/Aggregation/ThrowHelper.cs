namespace Cistern.SystemLinq.Aggregation;

using System;
using System.Diagnostics.CodeAnalysis;

internal static class ThrowHelper
{
    // System.Linq's own message; its span paths, through MemoryExtensions and CoreLib, end it with a full stop
    [DoesNotReturn]
    internal static void ThrowNoElementsException() => throw new InvalidOperationException("Sequence contains no elements");
}
