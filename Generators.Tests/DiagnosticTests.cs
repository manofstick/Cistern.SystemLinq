namespace Cistern.Generators.Tests;

using Microsoft.CodeAnalysis;
using System.Linq;
using Xunit;

// each rule broken once, in an operator written beside the library's own; it is reported there, and nothing else is
public class DiagnosticTests
{
    private const string Container = "[Operator]\ninternal static partial class Probe";

    private const string Node =
        """
        internal sealed partial class Node<T> : EnumerableNode<T>
        {
            [Source] private readonly EnumerableNode<T> _source;
            [Propagate] private readonly Func<T, bool> _predicate;
        }
        """;

    private const string Push =
        """
        internal ref partial struct Push<T, TResult, TNext>
        {
            public bool ProcessNext(T input) =>
                !_predicate(input)
                || _next.ProcessNext(input);
        }
        """;

    private const string Pull =
        """
        internal partial struct Pull<T, TEnumerator>
        {
            public bool MoveNext() => _source.MoveNext();

            public T Current => _source.Current;
        }
        """;

    private static string Operator(string container = Container, string node = Node, string push = Push, string pull = Pull, string more = "") =>
        $$"""
        namespace Cistern.SystemLinq.Probing;

        using Cistern.SystemLinq.Chain;
        using System;

        {{container}}
        {
        {{node}}

        {{push}}

        {{pull}}
        }

        {{more}}
        """;

    // the rule's id, once, in the probe, and nothing else reported; a generator's rule leaves the operator unwritten
    private static void Reports(string id, string probe, bool written = false)
    {
        var result = Harness.Run(probe);

        var diagnostic = Assert.Single(result.Ours);
        Assert.Equal(id, diagnostic.Id);
        Assert.Equal(Harness.ProbePath, diagnostic.Location.GetLineSpan().Path);
        Assert.Equal(written, result.Generated.Any(hint => hint.Contains("Probing")));
    }

    [Fact]
    public void Library_IsClean()
    {
        var result = Harness.Run(null);

        Assert.Empty(result.Ours);
        Assert.Empty(result.Compiler.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.Equal(4, result.Generated.Length);
    }

    [Fact]
    public void Probe_IsClean()
    {
        var result = Harness.Run(Operator());

        Assert.Empty(result.Ours);
        Assert.Empty(result.Compiler.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.Contains(result.Generated, hint => hint.Contains("Probing"));
    }

    [Fact]
    public void Container_NotStatic() =>
        Reports("CSL0001", Operator(container: "[Operator]\ninternal partial class Probe"));

    [Fact]
    public void Container_NotPartial() =>
        Reports("CSL0001", Operator(container: "[Operator]\ninternal static class Probe"));

    [Fact]
    public void Container_Generic() =>
        Reports("CSL0001", Operator(container: "[Operator]\ninternal static partial class Probe<TOther>"));

    [Fact]
    public void Container_Nested() =>
        Reports("CSL0001", Operator(container: "internal static partial class Outer\n{\n[Operator]\ninternal static partial class Probe\n{\n}\n}\ninternal static partial class Unused"));

    [Fact]
    public void Part_Missing() =>
        Reports("CSL0002", Operator(pull: ""));

    [Fact]
    public void Part_WrongKind() =>
        Reports("CSL0002", Operator(push: Push.Replace("ref partial struct", "partial struct")));

    [Fact]
    public void Part_NotPartial() =>
        Reports("CSL0002", Operator(node: Node.Replace("sealed partial class", "sealed class")));

    [Fact]
    public void NodeBase() =>
        Reports("CSL0003", Operator(node: Node.Replace(" : EnumerableNode<T>", "")));

    [Fact]
    public void ReservedName() =>
        Reports("CSL0004", Operator(node: Node.Replace("<T>", "<TNext>").Replace("<T, bool>", "<TNext, bool>")));

    [Fact]
    public void TypeParameters_Push() =>
        Reports("CSL0005", Operator(push: Push.Replace("<T, TResult, TNext>", "<T, TNext, TResult>")));

    [Fact]
    public void TypeParameters_Pull() =>
        Reports("CSL0005", Operator(pull: Pull.Replace("<T, TEnumerator>", "<TEnumerator>")));

    [Fact]
    public void Source_Missing() =>
        Reports("CSL0006", Operator(node: Node.Replace("[Source] private readonly EnumerableNode<T> _source;", "")));

    [Fact]
    public void Source_Twice() =>
        Reports("CSL0006", Operator(node: Node.Replace("[Source] private readonly EnumerableNode<T> _source;", "[Source] private readonly EnumerableNode<T> _source;\n[Source] private readonly EnumerableNode<T> _other;")));

    [Fact]
    public void Source_NotANode() =>
        Reports("CSL0006", Operator(node: Node.Replace("[Source] private readonly EnumerableNode<T> _source;", "[Source] private readonly T[] _source;")));

    [Fact]
    public void Field_Unmarked() =>
        Reports("CSL0007", Operator(node: Node.Replace("[Propagate] private", "private")));

    [Fact]
    public void Field_Both() =>
        Reports("CSL0007", Operator(node: Node.Replace("[Propagate] private", "[Source, Propagate] private")));

    [Fact]
    public void Readonly_Filler() =>
        Reports("CSL0009", Operator(more: "internal ref struct Filler<TPush> : IPushFiller<TPush>\n    where TPush : allows ref struct\n{\n    public void Fill(ref TPush target) { }\n}"), written: true);

    [Fact]
    public void Readonly_Builder() =>
        Reports(
            "CSL0009",
            Operator(more:
                """
                internal struct Builder : IPullBuilder<Builder, int, int>
                {
                    public static int Build<TEnumerator, TFiller>(in Builder self, in TFiller filler)
                        where TEnumerator : struct, IPullEnumerator<int>
                        where TFiller : IPullFiller<TEnumerator>, allows ref struct
                        => 0;
                }
                """),
            written: true);
}
