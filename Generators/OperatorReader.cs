namespace Cistern.SystemLinq.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Linq;

// an [Operator]'s static class read into its model. Its parts are found by their fixed names, Node, Push and Pull, and
// their type parameters are matched by name, so nothing is renamed and no member is looked for by name
static class OperatorReader
{
    private static readonly SymbolDisplayFormat Format =
        SymbolDisplayFormat
        .FullyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    // the type parameters of the generated members and types, which a node's own never take
    private static readonly string[] Reserved = ["TResult", "TPush", "TFiller", "TBuilder", "TNext", "TEnumerator"];

    public static ReadResult Read(INamedTypeSymbol container)
    {
        if (container is not { IsStatic: true, Arity: 0, ContainingType: null }
            || !IsPartial(container))
            return ReadResult.Error(Diagnostics.Container, container, container.Name);

        if (Part(container, "Node", type => type.TypeKind == TypeKind.Class) is not { } node)
            return ReadResult.Error(Diagnostics.Part, container, container.Name, "Node", "class");
        if (Part(container, "Push", type => type is { TypeKind: TypeKind.Struct, IsRefLikeType: true }) is not { } push)
            return ReadResult.Error(Diagnostics.Part, container, container.Name, "Push", "ref struct");
        if (Part(container, "Pull", type => type is { TypeKind: TypeKind.Struct, IsRefLikeType: false }) is not { } pull)
            return ReadResult.Error(Diagnostics.Part, container, container.Name, "Pull", "struct");

        if (!IsEnumerableNode(node.BaseType, out var output))
            return ReadResult.Error(Diagnostics.NodeBase, node, container.Name);

        var nodeParameters = node.TypeParameters.Select(parameter => parameter.Name).ToList();
        if (nodeParameters.FirstOrDefault(name => Reserved.Contains(name)) is { } reserved)
            return ReadResult.Error(Diagnostics.ReservedName, node, container.Name, reserved);

        if (Mismatch(container, push, nodeParameters, ["TResult", "TNext"]) is { } pushMismatch)
            return pushMismatch;
        if (Mismatch(container, pull, nodeParameters, ["TEnumerator"]) is { } pullMismatch)
            return pullMismatch;

        IFieldSymbol? source = null;
        ITypeSymbol? input = null;
        var propagated = new List<FieldModel>();
        foreach (var field in node.GetMembers().OfType<IFieldSymbol>().Where(field => field is { IsStatic: false, IsConst: false, IsImplicitlyDeclared: false }))
        {
            var isSource = HasAttribute(field, "Cistern.SystemLinq.SourceAttribute");
            var isPropagated = HasAttribute(field, "Cistern.SystemLinq.PropagateAttribute");
            if (isSource == isPropagated)
                return ReadResult.Error(Diagnostics.Field, field, container.Name, field.Name);

            if (isSource)
            {
                if (source is not null
                    || !IsEnumerableNode(field.Type, out input))
                    return ReadResult.Error(Diagnostics.Source, field, container.Name);
                source = field;
            }
            else
            {
                propagated.Add(new FieldModel(field.Type.ToDisplayString(Format), field.Name, Parameter(field.Name)));
            }
        }

        if (source is null
            || input is null)
            return ReadResult.Error(Diagnostics.Source, node, container.Name);

        var model =
            new OperatorModel(
                container.ContainingNamespace.ToDisplayString(),
                container.Name,
                new EquatableArray<string>(nodeParameters.ToArray()),
                Constraints(node.TypeParameters),
                input.ToDisplayString(Format),
                output!.ToDisplayString(Format),
                source.Type.ToDisplayString(Format),
                source.Name,
                new EquatableArray<FieldModel>(propagated.ToArray()));

        return new ReadResult(model, null);
    }

    private static INamedTypeSymbol? Part(INamedTypeSymbol container, string name, System.Func<INamedTypeSymbol, bool> isKind) =>
        container.GetTypeMembers(name) is { Length: 1 } parts
        && isKind(parts[0])
        && IsPartial(parts[0])
            ? parts[0]
            : null;

    private static ReadResult? Mismatch(INamedTypeSymbol container, INamedTypeSymbol part, List<string> nodeParameters, string[] chain)
    {
        var expected = nodeParameters.Concat(chain).ToList();
        var actual = part.TypeParameters.Select(parameter => parameter.Name).ToList();
        if (actual.SequenceEqual(expected))
            return null;

        return ReadResult.Error(Diagnostics.TypeParameters, part, container.Name, part.Name, string.Join(", ", actual), string.Join(", ", expected));
    }

    private static bool IsPartial(INamedTypeSymbol type) =>
        type
        .DeclaringSyntaxReferences
        .Select(reference => reference.GetSyntax())
        .OfType<TypeDeclarationSyntax>()
        .Any(declaration => declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

    private static bool IsEnumerableNode(ITypeSymbol? type, out ITypeSymbol? element)
    {
        if (type is INamedTypeSymbol { MetadataName: "EnumerableNode`1" } named
            && named.ContainingNamespace.ToDisplayString() == "Cistern.SystemLinq")
        {
            element = named.TypeArguments[0];
            return true;
        }

        element = null;
        return false;
    }

    private static bool HasAttribute(IFieldSymbol field, string name) =>
        field.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == name);

    // a field's parameter in the constructor and the fills: its name without the leading underscore
    private static string Parameter(string field)
    {
        var name = field.TrimStart('_');
        return SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? $"@{name}" : name;
    }

    // the node's constraints, as written, for the generated types that take its type parameters
    private static string Constraints(IEnumerable<ITypeParameterSymbol> parameters)
    {
        var clauses = new List<string>();
        foreach (var parameter in parameters)
        {
            var parts = new List<string>();
            if (parameter.HasReferenceTypeConstraint)
                parts.Add(parameter.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.Annotated ? "class?" : "class");
            else if (parameter.HasUnmanagedTypeConstraint)
                parts.Add("unmanaged");
            else if (parameter.HasValueTypeConstraint)
                parts.Add("struct");
            else if (parameter.HasNotNullConstraint)
                parts.Add("notnull");
            parts.AddRange(parameter.ConstraintTypes.Select(type => type.ToDisplayString(Format)));
            if (parameter.HasConstructorConstraint)
                parts.Add("new()");
            if (parameter.AllowsRefLikeType)
                parts.Add("allows ref struct");
            if (parts.Count > 0)
                clauses.Add($"\n        where {parameter.Name} : {string.Join(", ", parts)}");
        }

        return string.Concat(clauses);
    }
}
