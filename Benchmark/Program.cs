using BenchmarkDotNet.Running;

namespace Cistern.Benchmarks;

public static class Program
{
    public static void Main(string[] args)
    {
        WhereIdx.SanityCheck();
        SelectIdx.SanityCheck();
        WhereIdxSelectIdx.SanityCheck();
        SelectIdxWhereIdx.SanityCheck();
        WhereIdxSelect.SanityCheck();
        SelectIdxWhere.SanityCheck();
        SelectIdxDouble.SanityCheck();
        Where.SanityCheck();
        Select.SanityCheck();
        WhereSelect.SanityCheck();
        SelectWhere.SanityCheck();
        WhereString.SanityCheck();
        SelectString.SanityCheck();
        SelectWhereString.SanityCheck();
        WhereSelectString.SanityCheck();
        Maths.SanityCheck();
        MathsDouble.SanityCheck();
        WhereMaths.SanityCheck();

        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
