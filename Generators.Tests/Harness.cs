namespace Cistern.Generators.Tests;

using Cistern.SystemLinq.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

// the library's own sources, with a probe file beside them, compiled as the library's build compiles them: through the
// generator and then the analyzers
static class Harness
{
    public const string ProbePath = "Probe.cs";

    private static readonly CSharpParseOptions Parse = new(LanguageVersion.Latest);

    private static readonly SyntaxTree[] Library = ReadLibrary();

    private static readonly MetadataReference[] References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator)
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
        .ToArray();

    public sealed record Result(ImmutableArray<Diagnostic> Generator, ImmutableArray<Diagnostic> Analyzers, ImmutableArray<Diagnostic> Compiler, string[] Generated)
    {
        public IEnumerable<Diagnostic> Ours => Generator.Concat(Analyzers);
    }

    public static Result Run(string? probe)
    {
        var trees = probe is null ? Library : [.. Library, CSharpSyntaxTree.ParseText(probe, Parse, ProbePath)];
        var compilation =
            CSharpCompilation.Create(
                "Cistern.SystemLinq",
                trees,
                References,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, nullableContextOptions: NullableContextOptions.Enable));

        CSharpGeneratorDriver
            .Create([new OperatorGenerator().AsSourceGenerator()], parseOptions: Parse)
            .RunGeneratorsAndUpdateCompilation(compilation, out var generated, out var generatorDiagnostics);

        var analyzers = generated.WithAnalyzers([new ReadonlyAnalyzer()]).GetAnalyzerDiagnosticsAsync().Result;
        var hints =
            generated
            .SyntaxTrees
            .Select(tree => Path.GetFileName(tree.FilePath))
            .Where(name => name.EndsWith(".g.cs", StringComparison.Ordinal))
            .ToArray();

        return new Result(generatorDiagnostics, analyzers, generated.GetDiagnostics(), hints);
    }

    private static SyntaxTree[] ReadLibrary()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
            && !File.Exists(Path.Combine(directory.FullName, "Cistern.SystemLinq.slnx")))
            directory = directory.Parent;
        if (directory is null)
            throw new InvalidOperationException("the repository root is not above " + AppContext.BaseDirectory);

        var library = Path.Combine(directory.FullName, "SystemLinq");
        return
            Directory
            .EnumerateFiles(library, "*.cs", SearchOption.AllDirectories)
            .Where(path =>
                !IsUnder(library, path, "obj")
                && !IsUnder(library, path, "bin"))
            .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), Parse, path))
            .ToArray();
    }

    private static bool IsUnder(string root, string path, string folder) =>
        Path.GetRelativePath(root, path).StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal);
}
