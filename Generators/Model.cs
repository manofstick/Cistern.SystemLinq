namespace Cistern.SystemLinq.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// what the generator reads from an [Operator], as text and values only, so the incremental pipeline compares one run's
// with the last and writes nothing when they are equal (a symbol or a Location would hold a compilation)
sealed record OperatorModel(
    string Namespace,
    string Container,
    EquatableArray<string> NodeParameters,
    string NodeConstraints,
    string In,
    string Out,
    string SourceType,
    string SourceField,
    EquatableArray<FieldModel> Propagated)
{
    public string HintName => $"{Namespace}.{Container}.Operator.g.cs";
}

sealed record FieldModel(string Type, string Name, string Parameter);

sealed record LocationModel(string FilePath, TextSpan Span, LinePositionSpan LineSpan)
{
    public static LocationModel? From(ISymbol symbol) =>
        symbol.Locations.FirstOrDefault(location => location.IsInSource) is { } location
            ? new LocationModel(location.SourceTree!.FilePath, location.SourceSpan, location.GetLineSpan().Span)
            : null;

    public Location ToLocation() => Location.Create(FilePath, Span, LineSpan);
}

sealed record DiagnosticModel(DiagnosticDescriptor Descriptor, LocationModel? Location, EquatableArray<string> Arguments)
{
    public Diagnostic ToDiagnostic() =>
        Diagnostic.Create(Descriptor, Location?.ToLocation() ?? Microsoft.CodeAnalysis.Location.None, Arguments.ToArray<object>());
}

// an operator's model, or why there is none
sealed record ReadResult(OperatorModel? Model, DiagnosticModel? Diagnostic)
{
    public static ReadResult Error(DiagnosticDescriptor descriptor, ISymbol at, params string[] arguments) =>
        new(null, new DiagnosticModel(descriptor, LocationModel.From(at), new EquatableArray<string>(arguments)));
}

readonly struct EquatableArray<T>(T[] items) : IEquatable<EquatableArray<T>>, IEnumerable<T>
    where T : IEquatable<T>
{
    private readonly T[]? _items = items;

    public int Count => _items?.Length ?? 0;

    public bool Equals(EquatableArray<T> other) => this.SequenceEqual(other);

    public override bool Equals(object? obj) =>
        obj is EquatableArray<T> other
        && Equals(other);

    public override int GetHashCode()
    {
        var hash = 17;
        foreach (var item in this)
            hash = hash * 31 + item.GetHashCode();
        return hash;
    }

    public TOut[] ToArray<TOut>() => this.Cast<TOut>().ToArray();

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)(_items ?? [])).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
