using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// Sum, Average, Min and Max under a Where, so a span in hand is pushed its survivors
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class WhereMaths : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<WhereMaths>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<WhereMaths>("Average",
            ("HandcodedAverage", static b => b.HandcodedAverage()),
            ("SystemLinqAverage", static b => b.SystemLinqAverage()),
            ("CisternAverage", static b => b.CisternAverage()));
        Sanity.Check<WhereMaths>("Min",
            ("HandcodedMin", static b => b.HandcodedMin()),
            ("SystemLinqMin", static b => b.SystemLinqMin()),
            ("CisternMin", static b => b.CisternMin()));
        Sanity.Check<WhereMaths>("Max",
            ("HandcodedMax", static b => b.HandcodedMax()),
            ("SystemLinqMax", static b => b.SystemLinqMax()),
            ("CisternMax", static b => b.CisternMax()));
    }
}
