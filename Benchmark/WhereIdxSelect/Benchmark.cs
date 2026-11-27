using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// an indexed Where then a Select
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class WhereIdxSelect : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<WhereIdxSelect>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<WhereIdxSelect>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<WhereIdxSelect>("ToList",
            ("HandcodedToList", static b => b.HandcodedToList()),
            ("SystemLinqToList", static b => b.SystemLinqToList()),
            ("CisternToList", static b => b.CisternToList()));
        Sanity.Check<WhereIdxSelect>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
    }
}
