using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// Sum, Average, Min and Max straight over the source, so a span in hand goes to the vector loops
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class Maths : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<Maths>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<Maths>("Average",
            ("HandcodedAverage", static b => b.HandcodedAverage()),
            ("SystemLinqAverage", static b => b.SystemLinqAverage()),
            ("CisternAverage", static b => b.CisternAverage()));
        Sanity.Check<Maths>("Min",
            ("HandcodedMin", static b => b.HandcodedMin()),
            ("SystemLinqMin", static b => b.SystemLinqMin()),
            ("CisternMin", static b => b.CisternMin()));
        Sanity.Check<Maths>("Max",
            ("HandcodedMax", static b => b.HandcodedMax()),
            ("SystemLinqMax", static b => b.SystemLinqMax()),
            ("CisternMax", static b => b.CisternMax()));
    }
}
