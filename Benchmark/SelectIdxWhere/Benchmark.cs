using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// an indexed Select then a Where
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class SelectIdxWhere : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<SelectIdxWhere>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<SelectIdxWhere>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<SelectIdxWhere>("ToList",
            ("HandcodedToList", static b => b.HandcodedToList()),
            ("SystemLinqToList", static b => b.SystemLinqToList()),
            ("CisternToList", static b => b.CisternToList()));
        Sanity.Check<SelectIdxWhere>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
    }
}
