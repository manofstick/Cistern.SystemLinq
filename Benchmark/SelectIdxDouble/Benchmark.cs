using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class SelectIdxDouble : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<SelectIdxDouble>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
    }
}
