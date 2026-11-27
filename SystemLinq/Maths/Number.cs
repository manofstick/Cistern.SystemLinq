namespace Cistern.SystemLinq.Maths;

using System.Numerics;

/// <summary>
/// Facts about a numeric type that the aggregators branch on. A readonly static is a constant to the JIT once the class
/// is initialised, so the branch it guards is resolved per instantiation.
/// </summary>
/// <remarks>
/// Each is found by arithmetic rather than by the interfaces <typeparamref name="T"/> implements: under native AOT the
/// trimmer may drop those from <see cref="System.Type.GetInterfaces"/>.
/// </remarks>
internal static class Number<T>
    where T : struct, INumber<T>
{
    /// <summary>The type holds whole numbers only, so a sum is order-independent and can overflow.</summary>
    public static readonly bool IsIntegral = T.One / (T.One + T.One) == T.Zero;

    /// <summary>An unsigned type wraps below zero.</summary>
    public static readonly bool IsSigned = T.IsNegative(unchecked(T.Zero - T.One));
}
