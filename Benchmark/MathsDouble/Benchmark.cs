using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// as Maths over double: the sums in order, Min and Max in vectors
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class MathsDouble : DoubleSourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<MathsDouble>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<MathsDouble>("Average",
            ("HandcodedAverage", static b => b.HandcodedAverage()),
            ("SystemLinqAverage", static b => b.SystemLinqAverage()),
            ("CisternAverage", static b => b.CisternAverage()));
        Sanity.Check<MathsDouble>("Min",
            ("HandcodedMin", static b => b.HandcodedMin()),
            ("SystemLinqMin", static b => b.SystemLinqMin()),
            ("CisternMin", static b => b.CisternMin()));
        Sanity.Check<MathsDouble>("Max",
            ("HandcodedMax", static b => b.HandcodedMax()),
            ("SystemLinqMax", static b => b.SystemLinqMax()),
            ("CisternMax", static b => b.CisternMax()));
    }
}
