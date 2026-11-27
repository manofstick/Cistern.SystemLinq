using System;
using System.Linq;

namespace Cistern.Benchmarks;

// every row of a category against its first (the hand-coded baseline), over every container and a spread of lengths
static class Sanity
{
    private static readonly int[] Lengths = [0, 1, 2, 10, 1000];

    public static void Check<TBenchmark>(string category, params (string Name, Func<TBenchmark, object> Run)[] rows)
        where TBenchmark : ISourceBenchmark, new()
        => Check<TBenchmark>(_ => { }, category, rows);

    public static void Check<TBenchmark>(Action<TBenchmark> configure, string category, params (string Name, Func<TBenchmark, object> Run)[] rows)
        where TBenchmark : ISourceBenchmark, new()
    {
        foreach (var containerType in Enum.GetValues<ContainerTypes>())
        {
            foreach (var length in Lengths)
            {
                var benchmark = new TBenchmark { Length = length, ContainerType = containerType };
                configure(benchmark);
                benchmark.SetupData();

                var expected = Outcome(rows[0].Run, benchmark);
                foreach (var (name, run) in rows.Skip(1))
                {
                    var actual = Outcome(run, benchmark);
                    if (!Same(expected, actual))
                        throw new Exception($"{typeof(TBenchmark).Name}.{name} ({category}, {containerType}, {length}) differs from {rows[0].Name}");
                }
            }
        }
    }

    // the result, or the type of the exception thrown (an empty source's Min, Max or Average)
    private static object Outcome<TBenchmark>(Func<TBenchmark, object> run, TBenchmark benchmark)
    {
        try
        {
            return run(benchmark);
        }
        catch (Exception e)
        {
            return e.GetType();
        }
    }

    private static bool Same(object expected, object actual) =>
        (expected, actual) switch
        {
            (Array e, Array a) =>
                e.GetType() == a.GetType()
                && e.Cast<object>().SequenceEqual(a.Cast<object>()),
            (System.Collections.IList e, System.Collections.IList a) =>
                e.GetType() == a.GetType()
                && e.Cast<object>().SequenceEqual(a.Cast<object>()),
            _ => expected.Equals(actual),
        };
}
