using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// Select from a reference type then Where, so the Select level is shared code
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class SelectWhereString : StringSourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<SelectWhereString>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<SelectWhereString>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<SelectWhereString>("ToList",
            ("HandcodedToList", static b => b.HandcodedToList()),
            ("SystemLinqToList", static b => b.SystemLinqToList()),
            ("CisternToList", static b => b.CisternToList()));
        Sanity.Check<SelectWhereString>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
    }
}
