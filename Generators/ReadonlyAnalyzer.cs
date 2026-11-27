namespace Cistern.SystemLinq.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Linq;

// a filler or builder is held by ref readonly (Erase.Deref) and passed by in, so calling one that is not readonly copies
// it first: nothing goes wrong but the code the JIT is given
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ReadonlyAnalyzer : DiagnosticAnalyzer
{
    private static readonly string[] Interfaces = ["IPushFiller`1", "IPullFiller`1", "IPullBuilder`3"];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Diagnostics.Readonly];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(Analyze, SymbolKind.NamedType);
    }

    private static void Analyze(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type is not { TypeKind: TypeKind.Struct, IsReadOnly: false })
            return;

        if (type.AllInterfaces.FirstOrDefault(IsFillerOrBuilder) is { } implemented)
            context.ReportDiagnostic(Diagnostic.Create(Diagnostics.Readonly, type.Locations.FirstOrDefault(), type.Name, implemented.Name));
    }

    private static bool IsFillerOrBuilder(INamedTypeSymbol type) =>
        Interfaces.Contains(type.MetadataName)
        && type.ContainingNamespace.ToDisplayString() == "Cistern.SystemLinq.Chain";
}
