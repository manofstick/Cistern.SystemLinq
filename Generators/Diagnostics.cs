namespace Cistern.SystemLinq.Generators;

using Microsoft.CodeAnalysis;

// one id per rule. The generator's are reported where it cannot write the operator, which is then not written; the
// analyzers' are on code written by hand
static class Diagnostics
{
    private const string Category = "Cistern.SystemLinq.Generators";

    private static DiagnosticDescriptor Error(string id, string title, string message) =>
        new(id, title, message, Category, DiagnosticSeverity.Error, isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor Container = Error(
        "CSL0001", "Operator container",
        "{0} carries [Operator] but is not a non-generic, non-nested, static partial class");

    public static readonly DiagnosticDescriptor Part = Error(
        "CSL0002", "Operator part",
        "{0} has no single {1} declared as a partial {2}");

    public static readonly DiagnosticDescriptor NodeBase = Error(
        "CSL0003", "Operator node base",
        "{0}.Node does not derive from EnumerableNode<T>");

    public static readonly DiagnosticDescriptor ReservedName = Error(
        "CSL0004", "Reserved type parameter name",
        "{0}.Node's type parameter {1} is a name the generated members use; a node's are never TResult, TPush, TFiller, TBuilder, TNext or TEnumerator");

    public static readonly DiagnosticDescriptor TypeParameters = Error(
        "CSL0005", "Operator part type parameters",
        "{0}.{1} takes <{2}>; it takes <{3}>, the node's type parameters and then the chain's");

    public static readonly DiagnosticDescriptor Source = Error(
        "CSL0006", "Operator source",
        "{0}.Node has no single [Source] field of type EnumerableNode<T>");

    public static readonly DiagnosticDescriptor Field = Error(
        "CSL0007", "Operator node field",
        "{0}.Node's field {1} is not exactly one of [Source] and [Propagate]");

    public static readonly DiagnosticDescriptor Fault = Error(
        "CSL0008", "Generator failure",
        "the generator threw {0} on {1}: {2}");

    public static readonly DiagnosticDescriptor Readonly = Error(
        "CSL0009", "Filler or builder not readonly",
        "{0} is an {1} but not readonly, so each call through the ref readonly that holds it copies it");
}
