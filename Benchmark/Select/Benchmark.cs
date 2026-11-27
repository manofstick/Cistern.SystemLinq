using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Cistern.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public partial class Select : SourceBenchmark
{
    internal static void SanityCheck()
    {
        Sanity.Check<Select>("Sum",
            ("HandcodedSum", static b => b.HandcodedSum()),
            ("SystemLinqSum", static b => b.SystemLinqSum()),
            ("CisternSum", static b => b.CisternSum()));
        Sanity.Check<Select>("ToArray",
            ("HandcodedToArray", static b => b.HandcodedToArray()),
            ("SystemLinqToArray", static b => b.SystemLinqToArray()),
            ("CisternToArray", static b => b.CisternToArray()));
        Sanity.Check<Select>("Foreach",
            ("HandcodedForeach", static b => b.HandcodedForeach()),
            ("SystemLinqForeach", static b => b.SystemLinqForeach()),
            ("CisternForeach", static b => b.CisternForeach()));
    }
}
