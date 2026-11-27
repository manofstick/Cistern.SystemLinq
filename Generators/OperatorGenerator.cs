namespace Cistern.SystemLinq.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Linq;

// writes the plumbing of each [Operator] (PLAN.md, "Generator and chain protocol")
[Generator(LanguageNames.CSharp)]
public sealed class OperatorGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var operators =
            context
            .SyntaxProvider
            .ForAttributeWithMetadataName(
                "Cistern.SystemLinq.OperatorAttribute",
                static (node, _) => node is ClassDeclarationSyntax,
                static (target, _) => Read((INamedTypeSymbol)target.TargetSymbol));

        context.RegisterSourceOutput(operators, static (output, result) =>
        {
            if (result.Diagnostic is { } diagnostic)
                output.ReportDiagnostic(diagnostic.ToDiagnostic());
            if (result.Model is { } model)
                output.AddSource(model.HintName, OperatorWriter.Write(model));
        });
    }

    // an exception escaping a generator loses everything it writes, so it is reported at the type instead
    private static ReadResult Read(INamedTypeSymbol container)
    {
        try
        {
            return OperatorReader.Read(container);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var frame = exception.StackTrace?.Split('\n').FirstOrDefault()?.Trim() ?? "";
            return ReadResult.Error(Diagnostics.Fault, container, exception.GetType().Name, container.Name, $"{exception.Message} {frame}");
        }
    }
}
