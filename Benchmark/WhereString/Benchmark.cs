using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

// Where over a reference type, so every level of the chain is shared code
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class WhereString : StringSourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<WhereString>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<WhereString>("ToList",
            ("HandcodedToList", static b => b.HandcodedToList()),
            ("SystemLinqToList", static b => b.SystemLinqToList()),
            ("CisternToList", static b => b.CisternToList()));
        Sanity.Check<WhereString>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
        Sanity.Check<WhereString>("ForeachNone",
            ("HandcodedForeachNone", static b => b.HandcodedForeachNone()),
            ("SystemLinqForeachNone", static b => b.SystemLinqForeachNone()),
            ("CisternForeachNone", static b => b.CisternForeachNone()));
        Sanity.Check<WhereString>("ForeachAll",
            ("HandcodedForeachAll", static b => b.HandcodedForeachAll()),
            ("SystemLinqForeachAll", static b => b.SystemLinqForeachAll()),
            ("CisternForeachAll", static b => b.CisternForeachAll()));
    }
}
