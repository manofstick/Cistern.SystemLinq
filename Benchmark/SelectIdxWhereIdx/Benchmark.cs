using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class SelectIdxWhereIdx : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<SelectIdxWhereIdx>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<SelectIdxWhereIdx>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<SelectIdxWhereIdx>("ToList",
            ("HandcodedToList", static b => b.HandcodedToList()),
            ("SystemLinqToList", static b => b.SystemLinqToList()),
            ("CisternToList", static b => b.CisternToList()));
        Sanity.Check<SelectIdxWhereIdx>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
    }
}
