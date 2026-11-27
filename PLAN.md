# Cistern.SystemLinq — plan

## Goal

A LINQ to Objects whose public surface is System.Linq's own: extension methods over `IEnumerable<T>` returning
`IEnumerable<T>`, arrays, scalars. No value type is exposed. `using Cistern.SystemLinq;` in place of `using System.Linq;`
is the whole migration, given the project does not also import `System.Linq`: the SDK's `ImplicitUsings` adds it
globally, so a consumer with `ImplicitUsings` on needs `<Using Remove="System.Linq" />`, or every call is ambiguous
between the two `Enumerable`s. This repository turns `ImplicitUsings` off in `Directory.Build.props`.

Internally each operator is a heap node (`EnumerableNode<T>`, a class implementing `IEnumerable<T>`). When a query is run, by a
push (an aggregation such as `Sum`, `ToArray`) or a pull (`GetEnumerator`), the nodes build a fully typed struct chain in
one walk down the node list and back, so building is O(n) in the number of nodes, and the elements then flow through
that chain with no virtual call per element.

The design borrows the chain machinery of `../Cistern.ValueLinq` (push fillers, chain builders, `ErasedRef`), with the
difference that the node graph is not typed: a node holds its source as `EnumerableNode<T>`, and the source's concrete type is
discovered as the chain is built, through generic virtual methods, once per node per run.

First version: `Select`, `Where`, `ToArray`, `Sum`. No optimisations: no node collapses (`Where().Where()`,
`Select().Select()`, `Where().Select()` stay separate nodes), no requests between nodes (no count, no `CopyTo`, no
span batches), no aggregations answered by a node, no SIMD.

## Design

### `EnumerableNode<T>`

```csharp
namespace Cistern.SystemLinq;

internal abstract class EnumerableNode<T> : IEnumerable<T>
{
    // push: the aggregator's chain, TPush, is built from the source end; each node passes its source a filler that
    // wraps the one it was given, and the source container declares the chain, fills it and loops into it
    internal abstract TResult CreateViaPush<TResult, TPush, TFiller>(in TFiller filler)
        where TPush : IPushEnumerator<T, TResult>, allows ref struct
        where TFiller : IPushFiller<TPush>, allows ref struct;

    // pull: the descent defines the chain's type, the source's enumerator innermost; the top allocates the heap
    // enumerator holding it and fills it in place on the way back
    internal abstract TResult CreateViaPull<TResult, TBuilder>(in TBuilder builder)
        where TBuilder : IPullBuilder<TBuilder, T, TResult>, allows ref struct;

    public IEnumerator<T> GetEnumerator() => CreateViaPull<IEnumerator<T>, EnumeratorBuilder<T>>(default);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

`EnumerableNode<T>` is internal. Each `GetEnumerator` and each aggregation builds a fresh chain, so a query is re-runnable and two
enumerations are independent.

### Chain contracts (internal, in `Chain/`)

- `IPushEnumerator<T, TResult>`: `bool ProcessNext(T)` (false stops the source), `TResult GetResult()`, `Dispose()`.
  The result type is the chain's, fixed by the aggregator at its top (see "Generator and chain protocol").
  Push enumerators are `ref struct`s: a push chain lives only on the stack of the call that runs it.
- The top of a push chain is the aggregator itself (`Sum`, `ToArray`), filled through a construct filler holding its
  arguments, which writes it in its slot (ValueLinq's `Construct`); an aggregator is never built elsewhere and copied in.
- `IPushFiller<TPush>`: `void Fill(ref TPush target)`. Each node's filler is a `readonly ref struct` holding the
  node's configuration (selector, predicate) and an `ErasedRef` to the filler above (a ref field cannot refer to a ref
  struct, CS9050; same workaround as ValueLinq's `Chain/ErasedRef.cs`). A forwarder's `Fill` writes its own fields and
  fills its `_next` field through the filler above, so no level of the chain is copied.
- `IPullEnumerator<T>`: `void Start()`, `bool MoveNext()`, `T Current`, `Dispose()`. `Start` runs down the chain from
  the enumerator's first `MoveNext` (again only if it threw, as System.Linq's iterators retry opening their source);
  a container opens its source there, so no `MoveNext` tests for a first call. These are ordinary structs, not ref structs: the
  `IEnumerator<T>` that `GetEnumerator` returns outlives the call, so the chain lives on the heap as the one field of
  `Enumerator<T, TChain> : IEnumerator<T>` (the only virtual call per element, at the top).
- The pull chain is built in place inside that heap object, never assembled on the stack and copied up level by level
  (each level wrapping the one below would copy an ever larger struct). As ValueLinq's push fillers do, two ref struct
  chains do the building:
  - **Down: `IPullBuilder<TSelf, T, TResult>`, defining the type.** Each node passes its source a `readonly ref struct`
    builder holding its configuration (selector, predicate) and an `ErasedRef` to the builder above. The descent ends
    at the container, the first point where the innermost enumerator type is known.
  - **Up: `IPullFiller<TEnumerator>`, filling in place.** The container calls
    `TBuilder.Build<TEnumerator, TFiller>(in builder, in filler)` with a filler for its own enumerator. `Build` is a
    `static abstract` taking the builder by `in`, not an instance method: called on a type-parameter receiver that
    allows ref struct, an instance method's receiver counts as a mutable `ref`, and the "method arguments must match"
    rule then rejects passing a ref struct filler that refers to the caller's parameters (CS8350/CS9077; `scoped` on the
    parameter does not help). An `in` argument is exempt from that rule. Each node's `Build` calls the
    builder above with its own enumerator type wrapped around `TEnumerator` (`Select.Pull<TSource, T, TEnumerator>`) and
    a filler (a `readonly ref struct` referring to its builder and to the filler below) whose `Fill(ref target)` writes
    the node's own fields and fills `target._source` through the filler below.
  - **Top: `EnumeratorBuilder<T>`.** Its `Build<TChain, TFiller>` allocates `new Enumerator<T, TChain>()` once the
    whole type is known and calls `filler.Fill(ref enumerator._chain)`, so each field of the chain is written once,
    where it lives.
- `Enumerator<T, TChain>` lifecycle, as System.Linq's iterators behave: the chain (and through it the source's
  enumerator) is disposed as soon as `MoveNext` returns false, and by `Dispose`, once; `MoveNext` after either returns
  false; `Current` before the first `MoveNext` or after the end is `default`; `Reset` throws `NotSupportedException`.
  `MoveNext` holds only the running case, the chain's levels inlined into it; starting and finishing are in a
  `NoInlining` `MoveNextUncommon`. `Current` is read from the chain (`_state == Running ? _chain.Current : default`),
  never copied out of it: the chain is on the heap, so each copy of a reference costs a write barrier per element.
  For the same reason no level holds what it can read again (the array container reads `_array[_index]`); a level
  holds only what it computed or consumed (`Select`'s result, `Where`'s element). Holding the element was tried
  (2026-11-23) to make `Current` default at the end: on `dotnet-fix3` it put `CORINFO_HELP_ASSIGN_REF` in the loop and
  spilled the Select level's address across it; handed to the runtime side as
  `~/Cistern/runtime/HELD-CURRENT-WRITE-BARRIER.md` (repro `~/Cistern/jit-compare/held-current/`).
- `SimpleEnumerator<T, TChain>`, the host of a chain that keeps that lifecycle by itself
  (`IPullEnumerator<T>.IsTrivial`, a static virtual, default false): the chain only, started as it is built, no
  `_state`. `EnumeratorBuilder` picks it when `TChain.IsTrivial`, a constant per instantiation. What a trivial chain
  promises is on `IsTrivial`: `Start` may run at build, `Dispose` need not run at the end and may run twice, `MoveNext`
  is false after the end and after `Dispose`, `Current` is default before the first element, after the last and after
  `Dispose`. Each piece costs nothing in the loop:
  - `ArrayNode.Pull` folds its lifecycle into its index: -1 before the first element, -2 after the last and after
    `Dispose`, so the next index (-1) fails `MoveNext`'s unsigned test; `Current` is
    `_index < 0 ? default : _array[_index]`, and the JIT folds that test into `MoveNext`'s (the Tier1 loop of
    `Select(s => s.Length)` over a `string[]` is the same 19 instructions with and without it).
  - Each operator's `Pull` resets what it holds (`_current = default`) on the false branch of `MoveNext` and in
    `Release()`, so both run once per enumeration. Storing null needs no write barrier.
  - The generator writes `public static bool IsTrivial => TEnumerator.IsTrivial;` into every operator's `Pull` (a row
    of the protocol table). That is right while every operator's `Start` only passes on to its source; an operator
    with a start of its own (a buffer built on the first `MoveNext`) must answer false, and the generator then needs a
    way to say so.
  - `SimpleEnumerator.MoveNext` is written as a branch (`if (_chain.MoveNext()) return true; return false;`): as
    `=> _chain.MoveNext()` the JIT kept the inlined result as a 0/1 value and tested it, three instructions per
    element.

  Against the `_state` host, its Tier1 loop on `dotnet-fix3` drops two tests of `_state` per element (in `MoveNext`
  and in `Current`): 19 instructions against 23. A `List<T>` or `IEnumerable<T>` source keeps the `_state` host.

### Source handling in every operator

There is no deferred-typing node (ValueLinq's `IEnumerable` node): the source's type is checked once, when the operator
is called, by one shared helper, `From` on the static `EnumerableNode` beside `EnumerableNode<T>`:

```csharp
internal static EnumerableNode<T> From<T>(IEnumerable<T> source) => source switch
{
    EnumerableNode<T> node        => node,          // a Cistern chain: wrap it directly
    T[] array                     => new ArrayNode<T>(array),
    List<T> list                  => new ListNode<T>(list),
    _                             => new EnumeratorNode<T>(source),
};
```

Every public method validates its arguments eagerly, in System.Linq's order and with its parameter names (`source`, then
`selector`/`predicate`), throwing `ArgumentNullException`. `Select`/`Where` return a new node over
`EnumerableNode.From(source)`; aggregations call `EnumerableNode.From(source)` and push. A public method does nothing
else: any shortcut (an `ICollection<T>` sized through `Count` and copied through `CopyTo`, …) belongs to the pipeline, in
a later pass, never to a check in the public method.

### Containers (`Containers/`)

Each implements both directions and writes its loop by hand. Each is named for the source type it recognises;
`EnumeratorNode<T>`, the fallback, knows nothing of its source but its `IEnumerator<T>`.

| Node | Push | Pull enumerator |
| --- | --- | --- |
| `ArrayNode<T>` | `for` over the array | index over the array |
| `ListNode<T>` | `List<T>.Enumerator` (keeps the version check, so a selector that mutates the list throws) | `List<T>.Enumerator` |
| `EnumeratorNode<T>` | `IEnumerator<T>` in `using` | wraps the `IEnumerator<T>` |

Pulled, the `List<T>` and `IEnumerable<T>` containers take the source's enumerator in `Start`, on the first `MoveNext`, as
System.Linq's iterators do: an enumerator disposed unmoved never opens the source, and a list changed between
`GetEnumerator` and the first `MoveNext` is read as changed rather than thrown on.

Push in a container: declare `TPush chain = default`, `filler.Fill(ref chain)`, loop while `ProcessNext` is true, then
`chain.GetResult()`, with `chain.Dispose()` (and the source enumerator's) in a `finally`.

### Operators (`Nodes/`)

One file per operator, as a `static partial class` holding `Node`, `Push`, `PushFiller`, `Pull`, `PullBuilder`.

- `Select<T, U>(Func<T, U>)` and `Select<T, U>(Func<T, int, U>)`.
- `Where<T>(Func<T, bool>)` and `Where<T>(Func<T, int, bool>)`.

System.Linq semantics to keep: the selector runs in `MoveNext` and the result is stored, so it runs exactly once per
element however often `Current` is read; the indexed overloads count in `checked` arithmetic (overflow throws past
`int.MaxValue` elements); `Reset` throws `NotSupportedException`; `Dispose` disposes the source enumerator and is
idempotent.

### Plumbing written by hand

Each operator carries plumbing that does not depend on what it does: the two `EnumerableNode<T>` overrides, a push filler, a
pull filler and a pull builder (in `Cistern.SystemLinq.Tests/TestNodes.cs`, `TestIdentity` is about 60 lines of it
around a `ProcessNext`, a `MoveNext` and a `Current`). ValueLinq writes its equivalent with a Roslyn source generator
(`Cistern.ValueLinq.Generators`, from `[Operator]` and related attributes). This pass writes it by hand: four operators
do not pay for a generator, and writing them settles what a generator would have to emit (configuration fields copied
from filler to forwarder, the indexed operators' counters, which members stay hand-written). The generator that
replaces it is designed in "Generator and chain protocol".

### Aggregations (`Aggregation/`)

- `ToArray<T>()`: `EnumerableNode.ToArray` asks the node's `TryTo` with `SpanAllocators.Array` (a span in hand, see
  "Generator and chain protocol", amended 2026-11-25 and 2026-11-26), then its `TryGetSize`. Sized, it pushes into `ToSizedArray<T>`, an
  array of exactly the size (`GC.AllocateUninitializedArray`), written in place and returned as it is; a source that
  delivers more or fewer elements than its size throws `InvalidOperationException`. Unsized, it pushes into
  `ToArray<T>`, corefx's `SegmentedArrayBuilder<T>` (`SystemLinq/Corefx/`) over an eight-element scratch held in the
  aggregator, then rented segments. An empty result is `Array.Empty<T>()`. No `ICollection<T>` `Count`/`CopyTo` yet.
- `ToList<T>()` (2026-11-26): `EnumerableNode.ToList` asks `TryTo` with `SpanAllocators.List` (a `List<T>` of exactly
  the count, `CollectionsMarshal.SetCount`, written through `AsSpan`, so its capacity is its count), otherwise pushes
  into `ToList<T>`, which adds to a `List<T>` started empty (no presizing from `TryGetSize` yet).
- `Sum`: every System.Linq overload — `int`, `long`, `float`, `double`, `decimal`, their nullables, and the
  `Func<TSource, …>` selector forms. One generic aggregator over `INumber<T>` with a separate accumulator type
  (`float` accumulates in `double`, as System.Linq does), `checked` for `int`/`long`/`decimal` (`OverflowException`);
  a nullable variant skipping nulls. The selector forms are a `Select` node pushed into the aggregator.
- `Average`, `Min`, `Max` (2026-11-27), every overload of each (20, 23, 23): see "Generator and chain protocol",
  amended 2026-11-27. `MinBy`/`MaxBy` are still forwarded.

## Generator and chain protocol

Decided 2026-11-21, from an audit of `Cistern.ValueLinq.Generators` and spikes run on the stock runtime and on the one
carrying the constrained-call patch (`~/Cistern/jit-compare/dotnet-patched`; the patch is described in
`../Cistern.ValueLinq/ConstrainedCallPatch.md`). The optimisations are a later pass, but the protocol and the generator
are shaped for them now.

The target is the patched runtime. SystemLinq is a research project, asking whether this structure pays over
System.Linq, and is meant in the end to ship as System.Linq's replacement in a .NET built with the patch. It is
developed and debugged on the stock runtime, which is easier to work with; it is measured on the patched one, and a
choice that favours the patched runtime over the stock one is made for the patched one and noted here.

### What ValueLinq's generator shows

Most of its 4,700 lines decide what to write rather than write it, and each mechanism is a freedom it allowed: roles
found by name, arity and member-name suffix (`EndsWith("Create")`); a hand-written member displacing its generated
version (some fifteen `Writes…` flags, each a mode); `Push`/`Pull` type parameters mapped to the node's by position,
then renamed by symbol and by regex over constraint text; lifecycle hooks added one need at a time (`Start`, `Begin`,
`Initialise`/`AllowInitialise`, `ChainOptions` fields); eight attributes as independent pipelines, which cannot see
each other's output; checks split between the generator, three analyzers and a diagnostic-only generator. Its request
dispatch and chain rebuilding (`[Answerer]`, `[PushOptimization]`, `[PullOptimization]`, `Rebuild`, `[ChainBuilder]`)
answer its own design, struct nodes in a typed graph. Its `[Puller]` and `[Aggregator]` defaults answer a constraint
this design shares (below). SystemLinq gives up the freedoms rather than carry the machinery.

### Chain protocol

- The push chain carries its result type: `IPushEnumerator<T, TResult>` with a non-generic `TResult GetResult()`, and
  `CreateViaPush<TResult, TPush, TFiller>` constrains `TPush : IPushEnumerator<T, TResult>`. The patch makes a
  constrained call on a shared generic struct direct and inlinable only for an instance, non-generic method on a value
  type; a generic `GetResult<TResult>` stays an indirect call through the method dictionary, and in shared code that
  call takes the chain's address, so the whole method, its loop included, keeps the chain in memory (over `string`,
  the sum and the delegate loaded and stored per element). Carrying the type is byte-identical for value types. Handing
  the aggregator a `ref` to the caller's result was tried and rejected: the `ref` is live across the loop, a register
  the loop's state then spills from, and a reference result costs a write barrier.

  This choice favours the patched runtime. A reference result (`ToArray`'s `T[]`, a `First` over strings) puts a
  reference type in every forwarder's type arguments, so a chain over value types becomes shared code; on the stock
  runtime every call into a shared struct is indirect, and measured on the library (2026-11-21, every `ToArray` row of
  the benchmarks' sanity checks, `int` elements) each element then costs an indirect `ProcessNext` (five indirect
  calls and five runtime lookups per container method, against one and one with `GetResult<TResult>`), where the
  patched runtime drops the one it had. A release for the stock runtime goes back to `IPushEnumerator<T>` with a
  generic `GetResult<TResult>()`: no worse than carrying the type wherever the elements are value types, and its one
  cost, the chain kept in memory where the elements are reference types, falls on code that is shared on the stock
  runtime anyway.
- Optimizations are requests on the chain built for the run, not virtual methods on the nodes and not rewrites when
  the query is built. The container's `CreateViaPush`/`CreateViaPull` is the one place that knows both the source's
  real type and the chain's full type, so a request costs no walk beyond the one that builds the chain, and folds per
  instantiation.
- Amended 2026-11-24: a question that depends on the node graph alone, not on the chain's type or the elements in
  hand, is a plain (non-generic) virtual on `EnumerableNode<T>`, asked before the chain is built, so the aggregator's
  type can depend on the answer (as ValueLinq's `GetCountInformation` chooses `ToArrayForward` or its builder). A
  plain virtual is a vtable call, about 1–2 ns a node, against the generic virtual dispatch of a chain build. The
  first is `TryGetSize(out int)`: the exact number of elements a run will deliver, known without running user code
  or opening the source. The containers answer it (`ArrayNode`, `ListNode`), the operators that keep the count
  forward it (`Select`, `SelectIdx`), every other node takes the default, false. The size is a contract: an
  aggregator given it may throw on any other number. Span offers, destinations and ranges stay requests on the chain.
- Amended 2026-11-25: an aggregation over a source with a span is a plain virtual on the node, answered before any
  chain is built. `TryGetSpanAndFilter(out ReadOnlySpan<T>, out Func<T, bool>?)` (first `TryGetSpan`) is answered by
  the containers, with no filter, (`ArrayNode`, `ListNode`
  through `CollectionsMarshal.AsSpan`, without the list's version check, as System.Linq reads it; the enumerator's
  check, which the suite pins, is untouched). `TryToArray(out T[])` is the whole of `ToArray`: by default the span
  copied; `Select` and `SelectIdx` loop by the span's own index into an array of its length, as System.Linq's `Fill`;
  `Where` and `WhereIdx` run ValueLinq's two passes (`Aggregation/SpanFilter.cs`: a mask bit per element, on the stack
  up to 8,192 elements, then the survivors copied into an exact array). Only a node directly over a container
  answers. It exists because the push protocol hands an aggregator the element alone, so its write is indexed by a
  counter of its own, which loop cloning does not remove (`CLONE-INDEX-SECOND-IV.md`, declined on the runtime side
  2026-11-25).
  `TryToArray` takes a filter (`Func<T, bool>?`), a `Where`'s predicate over the node's elements, passed down by the
  `Where` above it, for `span.Select(f).Where(p).ToArray()`: a `Where` whose source has no span asks it to filter by
  its predicate; `Select`/`SelectIdx` over a span then run the selector and the filter in turn per element (the push's
  order) into a buffer rented at the span's length and copied out exact; a `Where` over a span with a filter from above
  tests it where its own predicate holds (`span.Where(p).Where(q)`). One filter only: a `Where` given one does not pass
  a second down. `WhereIdx` directly over a span takes one from above (2026-11-26, its index the span's; for what it
  passes down and offers, see the second 2026-11-26 amendment). A `Where` directly over a container also answers
  `TryGetSpanAndFilter`, with the span and its predicate (one only: a `Where` over a `Where` declines), so `Select`
  runs `span.Where(p).Select(f)` and `span.Where(p).Select(f).Where(q)` as one loop, per element `p`, then `f` where it
  holds, then `q` (System.Linq's `ArrayWhereSelectIterator` order, interleaved, not ValueLinq's two passes), into the
  rented buffer. `SelectIdx` and `WhereIdx` decline over a filtered span, as their index counts the survivors.
- Amended 2026-11-26: `TryToArray` became `TryTo(SpanAllocator<T>, Func<T, bool>?, out object?)`, shared by `ToArray`
  and `ToList`. `SpanAllocator<T>` (`Aggregation/SpanAllocator.cs`) is a delegate `object (int count, out Span<T>)`
  returning the result and a span over its exactly `count` elements, every one written before the result is returned;
  `SpanAllocators.Array` (`Array.Empty<T>()` at 0, else `GC.AllocateUninitializedArray`) and `SpanAllocators.List`.
  One delegate call per run, after the loop. The result is `object` so `TryTo` is a plain virtual, not a generic
  method on a generic class (a generic virtual is a `CORINFO_HELP_VIRTUAL_FUNC_PTR` lookup per call, see below); the
  caller, which chose the allocator, casts back (an inline type compare for a value type, a dictionary load and
  compare in shared code, the helper only on a mismatch). The span work is in `SpanFilter`: `WhereTo` (the two mask
  passes, a `TPredicate : ISpanPredicate<T>` struct: `SpanPredicate`, `IndexedSpanPredicate`, and `SpanPredicates<T, TFirst,
  TSecond>`, two predicate structs in turn, nested for `span.Where(p).Where(q).Where(r)`: the middle `Where` takes the
  span and `p` from below and `r` from above, so three `Where`s over a span run as one pass; a fourth declines) and
  `WhereSelectWhereTo`, which `Select` and `SelectIdx` call with their selector
  as a struct (`SpanSelector`, `IndexedSpanSelector`, each `Invoke(item, index)`) and dispatches on which of the
  predicate below and the filter above are null: neither, to `SelectTo` (allocate at the span's length, then `Fill`,
  a method of its own so the result is not live across the loop, indexed by the loop's own counter); otherwise to one
  generic loop over three structs, a missing one `AllPass`. Read from the listings (`dotnet-patched` and `dotnet-fix4`,
  Tier1): every struct `Invoke` inlines, `AllPass` and the unused index vanish, each shape compiles to the
  instructions of its hand-written loop, and `Fill` has no bounds checks (141 B `int`, 171 B `string`). `Fill`
  writes through a `Span<T>`, not the array: a reference-type store into `T[]` is `CORINFO_HELP_ARRADDR_ST` (the
  covariance check) per element, through the span one check up front then `CHECKED_ASSIGN_REF`. Merged into
  `SelectTo`, the loop spilled its counter (the result kept live across it), hence the split. On a stock runtime the
  struct `Invoke`s in shared (`__Canon`) code are not inlined, so a reference-type query there pays a call per
  element per struct, which a stock-runtime release would change. 863 tests pass.
- Amended 2026-11-26 (second): the filter of `TryTo` and of `TryGetSpanAndFilter` is a `Delegate?`, a `Func<T, bool>`
  or an indexed `Where`'s `Func<T, int, bool>`, tested once per call to pick `SpanPredicate` or `IndexedSpanPredicate`
  (no wrapping delegate, no per-element branch). An indexed predicate is only ever given the span's index, so it is
  carried only where that is its index:
  - `WhereIdx` directly over a container answers `TryGetSpanAndFilter` with the span and its predicate, so
    `span.Where((x, i) => …).Select(f)` (and `….Where(q)` above it, and `span.Where((x, i) => …).Where(q).Where(r)`)
    runs as one loop.
  - `WhereIdx` whose source has no span asks it to filter by its predicate, as `Where` does. `Select` and `SelectIdx`
    keep every element, so over a bare span the index the filter needs is the span's:
    `span.Select(f).Where((x, i) => …)` and `span.Select((x, i) => …).Where((x, i) => …)` run as one loop.
  - Declined: an indexed filter given to a `Where` or a `WhereIdx` (its index would count their survivors), or to a
    `Select` over a `Where` (the same); `SelectIdx` over any filtered span, as before. So
    `span.Where((x, i) => …).Select((x, i) => …)` stays on the push: the selector's index counts the survivors, which
    a counting predicate struct could carry, not built.
  `WhereSelectWhereTo` dispatches the seven pairs (predicate below: none, plain, indexed; filter above: the same, an
  indexed one only with no predicate), the rest `UnreachableException`. `ToArrayToList_IndexedAgreesWithThePush` checks
  seven indexed shapes over every source and the mask lengths against the push over an enumerable of the same items:
  the elements, and every user-code call with its index, in order. 907 tests pass.
- Amended 2026-11-27: `Sum`, `Average`, `Min` and `Max` (`EnumerableNode.Maths.cs`) ask `TryGetSpanAndFilter` before
  pushing. A span with no filter takes System.Linq's span loops, through `Maths/SIMD.cs`, Cistern.ValueLinq's, held to
  its `SIMDOptions.OnlyIfSame` (the enum gone: a System.Linq signature leaves no other mode), which is what System.Linq
  does: an `int` or `long` sum of at least four vectors in lanes, each lane's overflow gathered and tested after the
  loop, so it throws when a lane overflows though no prefix does, and misses a prefix that overflows when a later
  element of its lane brings it back, as System.Linq (`SumTests` pins both); an `int` average widened into `long` lanes;
  `long` averages summed as `long` sums; `float`, `double` and `decimal` summed in order; `int` and `long` `Min`/`Max`
  handed to `MemoryExtensions`, and the generic forms with their comparer too, as System.Linq hands them; `float` and
  `double` `Min`/`Max` in vectors, NaN tested a vector at a time for `Min` and passed over by `MaxNumber` for `Max`. A
  vector does not say which zero it saw first, where System.Linq's loop keeps the first of equal values, so a zero
  result is replaced by the span's first zero (`-0.0` or `+0.0`). A span with a filter (`Where` or `WhereIdx` over a
  container) pushes its survivors into the aggregator by the span's index (`Aggregation/SpanPush.cs`), so a list is read
  without its version check there too; otherwise the push. The aggregators (`Aggregation/Average.cs`, `Extremum.cs`)
  keep System.Linq's rules per type: the first NaN ends a `float`/`double` `Min` (the push stops, so a selector runs no
  further), NaN is held by `Max` only until a number arrives and a source of NaNs alone gives its last, nullable forms
  skip nulls and give null for none, the generic forms skip nulls where `T` admits them and otherwise throw on empty;
  `Average`'s sum starts at `-0`, so a lone `-0.0` keeps its sign as System.Linq's enumerator path (which starts at the
  first element) keeps it. System.Linq's "Sequence contains no elements" ends with a full stop on its span paths
  (CoreLib's resource) and not on its own; Cistern's has none. `Cistern.SystemLinq.Tests/MathsTests.cs` checks every
  overload against System.Linq's, to the bit (a float's sign of zero, a decimal's scale), over four sources, directly
  and under `Where`, `WhereIdx` and `Select`, at lengths around the vector widths, with NaNs, infinities, signed zeros,
  lane overflow and nulls. 913 tests pass. Not yet measured (benchmarks `Maths`, `MathsDouble`, `WhereMaths`): the
  run (`--filter '*Maths*'`, 324 cases, ~1 h 50 m, `dotnet-fix4`, turbo off, `taskset -c 2`, `--affinity 4`, artifacts
  `BenchmarkDotNet.Artifacts/maths-fix4-20261127/`) was started 2026-11-27 and stopped after 30 cases (in `run.out` only); it is to
  be run again whole. Those 30, Cistern's time over System.Linq's at 10 / 1,000 / 100,000: `Maths` `Average` (`int`)
  array 2.44 / 0.90 / 0.97, list 2.33 / 0.91 / 1.00, `yield` 1.28 / 0.93 / 1.00 (both 2.6–2.8× faster than the
  hand-coded scalar loop over a span); `Max` array 10: 28.4 ns against 5.6 ns. The fixed cost at length 10 (~10 ns
  `Average`, ~23 ns `Max`) is not yet looked into: `From` allocating the container node and the virtual
  `TryGetSpanAndFilter` call, where System.Linq tests the type in place and allocates nothing; for `Max` possibly
  `Number<int>`'s class-initialisation check or a call left uninlined (read the allocation column and `SIMD.Max`'s
  listing). `[MethodImpl(AggressiveInlining)]` was dropped from the imported `SIMD.cs`, to be put back only
  where the listings show a call left in a vector loop.
- The cost of building a chain, read 2026-11-25 from `string[]` → `Select(s => s.Length)` → `ToArray()` at length 1
  (Tier1 listings and the checked JIT's dump, `dotnet-fix4`, push path with `TryToArray` removed): the container's
  `CreateViaPush` is tight (filler, `ToSizedArray`, loop and result inlined, no `try`/`finally`, ~25 instructions before
  the first element). The fixed cost around it is two objects and three write barriers for the query (`ArrayNode` and
  `Select.Node`, against System.Linq's one iterator and two), and one `CORINFO_HELP_VIRTUAL_FUNC_PTR` per node per run:
  `CreateViaPush` is a generic method on the class `EnumerableNode<T>`, which has no vtable slot, so each level is a
  lookup in the runtime's generic-virtual cache, with dictionary loads in the operator's shared code. The JIT does not
  remove it: the receiver is `EnumerableNode<T>`, not exact, even where the node was just allocated (lost through
  `IEnumerable<T>` and `From`'s type test), and guarded devirtualization excludes generic virtual methods ("Generic
  virtual methods are not supported by guarded devirtualization, sorry"), where `TryGetSize` at the same site is
  guarded and inlined. Composing the full type into the nodes (struct nodes under one class, as ValueLinq) does not
  avoid it: a source whose type is known only at run time meets an operator's type arguments only through a generic
  method dispatched on one of them, so the lookups move to the operator calls rather than going. This design's answer
  is therefore what is in place: the generic-virtual build per run, with plain-virtual fast paths (`TryTo`) where
  a source in hand lets a node do the whole aggregation.
- A request is an instance, non-generic member of the chain's structs, its types from the struct's own type parameters
  alone (the patch's scope); the container (or a node that materialises) serves it through the ordinary `ProcessNext`
  or its loop. A pull request is made once the level below is filled (`Skip` asking an array's enumerator to
  `SkipAhead`); the pull side has its own, smaller table, as its requests are made at a different moment.
- The container offers and the chain answers, one call per request: the container says what it has ("n elements
  follow"), each level declines (`Where`, which changes the count) or passes it on (`Select`), and the aggregator
  answers whether it still wants the elements pushed. One member then serves both an aggregator that is answered
  without the loop (`Count`) and one that takes the offer as a size and is pushed as before (`ToArray`). Every answer
  is a constant per instantiation, so it folds as a "wants" flag would. (The spike's `WantsCount`/`AcceptCount` pair,
  the chain stating its needs first, took two calls.)
- An offer is additive: "this many more", never "the count is". A source of several parts (`Concat`, `SelectMany`'s
  inner sequences, `Join`'s inner one) is then several offers into one aggregator, and no aggregator or pass-through
  changes when such a source arrives; read the other way, every one already written would.
- Positions are one stateful range rather than separate requests: skip k, then take m, the remaining skip and take
  decremented by each part that serves them, so it is additive as the count is. `Skip`, `Take`, `ElementAt` and `First`
  are that request (the container pushing the one element, so a `Select` runs its selector once); `Last` and
  `ElementAt(^i)` are a count offer followed by a range, not requests of their own.
- A request that may skip user code and one that may not are separate requests, not one request with a flag, so each
  pass-through's answer stays a constant: a count that replaces the elements (`Count()`, which `Select` declines) and a
  count that is a probe and enumerates nothing (`TryGetNonEnumeratedCount`, `ToArray`'s size, which `Select` passes).
- A request is a hint. Every aggregator that makes one also works pushed element by element, as it is over a source
  that cannot serve it.
- What a request must keep is what a caller can rely on: the results, the exceptions and when they are thrown, the
  complexity (`Count` over an array or a list stays O(1)), and user code (how often a selector or predicate runs, and
  in what order). Which members of the source it touches is free: `ICollection<T>.Count` or another route, `CopyTo` or
  a span, an enumerator or none. System.Linq is no reference for the mechanism, as it is not consistent itself (it
  enumerates a list in some places and reads it through its span, without the version check, in others). Requests
  are chosen first by what the corefx suite pins on that line, and then by what pays; a corefx test that pins
  mechanism only is skipped, not satisfied (phase 7).
- Adding a request is a row of the generator's protocol table, and the defaults-only attribute, arriving with the first
  request, makes it nothing more for the structs written by hand; batches (`ProcessBatch(ReadOnlySpan<T>)`) can then
  wait until they pay.
- Declining is the default, written into every struct that implements the chain interfaces: an instance default
  interface member boxes a struct, and a static virtual is outside the patch.
- No fusion operators (`WhereSelect` and the like): a struct chain already inlines adjacent levels, and System.Linq
  fuses only because each of its levels is a virtual `MoveNext`.

Measured, `Count`, `ElementAt`, `Sum`, `ToArray` and `foreach` over `Select`, `Where` and `Skip` on an array, `int` and
`string`, fully optimised and tiered: over `int` the container reduces to the answer (`Count` is the array's length,
19 bytes) on both runtimes; over `string` the patched runtime folds every request, `Skip`'s pull request included (a
`cmova` against the length at fill), and at Tier1 inlines the pull levels and, through dynamic PGO, the delegates, while
the stock runtime keeps an indirect call and runtime lookups at every level, at Tier1 too.

### Generator

`Cistern.SystemLinq.Generators`, a netstandard2.0 incremental generator referenced as an analyzer by the library; one
pipeline per attribute, each target read into one model and written as one file. `TestIdentity`
(`Cistern.SystemLinq.Tests/TestNodes.cs`) stays written by hand: it counts each node's `CreateViaPush` and
`CreateViaPull` from inside its own overrides, which is how `ChainCoreTests` shows a run builds each node once, and
it is then a check of the chain machinery that does not depend on the generator. The generator is exercised outside
the library by its own tests.

- `[Operator]` on an operator's static class, which holds `Node`, `Push` and `Pull` by exactly those names.
- `Node` declares its base class, `EnumerableNode<T>`, one `[Source]` field and `[Propagate]` fields; any other field
  is an error (one that only a request reads waits for requests).
- `Push` takes the node's type parameters and then `TResult` (the chain's) and `TNext`, `Pull` the node's and then
  `TEnumerator`, matched by name and never renamed; the node's constraints are copied as written. `TResult`, `TPush`,
  `TFiller`, `TBuilder`, `TNext` and `TEnumerator` are reserved, so `Join`'s result is `T`, not System.Linq's
  `TResult`.
- Generated: the node's constructor (the source, then the propagated fields in declaration order), its
  `CreateViaPush`/`CreateViaPull` and its `FillPush`/`FillPull`; on `Push` and `Pull` their interfaces and
  constraints, `[StructLayout(LayoutKind.Auto)]` (the fields are split across two declarations), the propagated fields,
  `_next`/`_source`, a `Fill` writing them and handing back the slot beyond, `GetResult` and `Dispose` passed through,
  and every request's default; the push filler, the pull filler and the pull builder, each holding the node rather than
  its fields. Measured: per-element code identical to fields copied through the filler; the fill reads each field
  through the node, one load per operator per run.
- Written by hand: the node's base and fields; `Push`'s state and `ProcessNext`; `Pull`'s state, `MoveNext` and
  `Current`; the answers to the requests it opts into.
- The generator holds the protocol as a table, its own implementation: each member of the chain protocol
  (`ProcessNext`, `GetResult`, `Dispose`, each request) with its generated default and how an operator takes it over,
  so a new member is a new row rather than new emitting code. An attribute switch (`[Operator(Answers = …)]`, `Batches`, …) leaves a row's members to the hand-written side,
  and the compiler's missing-member error is the check. A `partial void` hook is called where it is written and
  removed by the compiler where it is not: `Filled()`, run once everything beyond the level is filled (below it for
  pull, above it for push), for a non-default starting value (the indexed operators' `_index = -1`) and for pull
  requests. It runs no user code: a push chain is filled before the container's `try`, so a throw there would skip
  `Dispose`, and a pull chain is filled at `GetEnumerator`, where System.Linq runs nothing before the first
  `MoveNext`. It covers everything ValueLinq's `Start` did (fifteen uses, each a constant or a value from the
  configuration, none reading the level beyond); ValueLinq merged a `Skip` into the level below by rebuilding the
  chain, where this design makes a pull request in `Filled()`. `Release()`, run before `Dispose` passes on, for state an operator owns (`SelectMany`'s inner enumerator,
  disposed before its source as System.Linq does). The generator never looks for a member by name.
- An operator of another shape (several sources, materialising, a different push protocol) takes no attribute and is
  written by hand whole, as the containers are; a shape gets an attribute once several operators share it.
- Aggregators and hand-written pull enumerators (the containers', a `Zip`'s) take an attribute that writes the
  declining defaults alone, with the same switches.
- The generator reports only what stops it generating, one diagnostic id per rule, and reports an exception of its
  own at the type rather than losing its output. A rule on hand-written code is an analyzer: fillers and builders
  `readonly` (`CSL0009`). The reserved names need none: the node's type parameters are the generator's to check
  (`CSL0004`), and a hand-written member clashing with a generated one is already the compiler's duplicate-member
  error. A small test suite compiles each bad shape and checks its diagnostic; the library's tests cover what the
  generated code does.
- Accepted when the four operators are generated, member for member what is written by hand now
  (but the fill through the node), the tests pass unchanged and the phase 1 disassembly is unchanged.

### Not yet designed

- The push protocol's begin and end phases: `Prepend` pushing before its source is opened (System.Linq never opens it
  for a `Prepend(x).First()`), `Except` and `Intersect` building their set from the second sequence before the first
  is opened (System.Linq's order, running the comparer and enumerating `second`: ValueLinq's `Begin`, run from
  `Initialise`), `Append` and `DefaultIfEmpty` pushing once the source has ended. The begin phase runs user code, so
  it is not `Filled()`: it runs inside the container's `try`, and may stop the push before the source is opened. They
  become rows of the generator's protocol table when those operators are taken on. The pull side has its start
  already: `IPullEnumerator<T>.Start()`, called down the chain from the enumerator's first `MoveNext` (and again only
  if it threw), where a container opens its source, so no `MoveNext` tests for a first call; a pull's begin phase is a
  level's own work in it.
- The request catalogue's members and signatures, with the optimisation pass, **deferred until the corefx surface is
  covered** (2026-11-21): the aim now is the architecture as plain push and pull with the JIT doing what it can, and
  requests then arrive one at a time, each with the first node or aggregator that needs it (the count offer with
  `Count`/`LongCount`/`Any`, the range with `Skip`/`Take`/`ElementAt`/`First`, the span offer with a sized `ToArray`),
  not as one block. A size is no longer one of them (`TryGetSize`, above). Its direction is decided (above: offers, additive, one range, user code as separate requests, the
  line between semantics and mechanism), better than ValueLinq's in folding at JIT time, needing no `Forward` plumbing
  or `CountInformation` walk, and no flags. Measured against ValueLinq's requests (`ValueLinq/Optimizations`), three
  gaps would leave it worse unless designed in when requests start:
  - **What travels is capability up, demand down.** The container offers what it has (a count, a span, indexing, a
    range of integers, reading backwards), and the answer coming down is what the chain wants (skip k and take m, push
    reversed, stop). So stated it covers `Reverse`, `Any`, `Contains` over a `Range` and an `OrderBy` answering
    `First` by selection, as ValueLinq's do. Before writing it, a spike should check that a demand answer (a struct
    returned through the levels) and the range's state, decremented across parts, still fold in shared code.
  - **A span offer.** `ToArray` over an array or a list copies the span (ValueLinq's `CopyTo` and `AsSpanSource`)
    rather than being pushed element by element. A list's span is used within one call only; a pull never holds it.
  - **A size total for several parts.** Settled by `TryGetSize`: a source of several parts answers the sum of its
    parts' sizes, or false if any part has none.
  - **A probe never opens its source.** `TryGetNonEnumeratedCount` over a `yield` method must not call
    `GetEnumerator`, so a container with nothing to offer gets an answer meaning "stop before opening".
  
  A part of a several-part source pushes into a chain it does not own, through an adapter that runs neither
  `GetResult` nor `Dispose`, so the chain's lifecycle runs once whatever its parts.
- Whether the `_state` host goes entirely. Its lifecycle can live in the levels instead, as the array's does: free
  where it folds into a test the level already makes (an index against a length; a `List<T>` read by index with its
  version check could start lazily that way, keeping System.Linq's timing of the version capture), one test per
  element where there is none (an `IEnumerator<T>` source, whose fast path is an interface call). With one such
  level the two places cost the same; with several (`SelectMany` over enumerables, `Concat` of two) the levels pay
  one test each per element and the host one, and each level must keep exactly-once disposal and the retry of a
  throwing `Start` itself. Decided with the first operators that have resources of their own (step 5: `SelectMany`,
  `Concat`), not before.
- A defaults attribute for hand-written chain structs: not now. The containers and aggregators write their empty
  `Start()`/`Dispose()` explicitly (2026-11-21); the question returns with the first request, when there are declines
  to write.

### Order of work

1. The protocol change, `IPushEnumerator<T, TResult>`, through the four operators, the two aggregations, the
   containers and the test nodes. **Done (2026-11-21)**; 334 tests pass, the benchmarks' sanity checks pass.
2. The generator for `[Operator]`, converting the four operators; the defaults-only attribute with
   the first request. **The four operators done (2026-11-21)**: `Generators/`, the attributes in
   `SystemLinq/OperatorAttributes.cs`, diagnostics `CSL0001`–`CSL0009`; 334 tests pass. Against the hand-written code,
   123 container, enumerator and builder methods compiled by the benchmarks' sanity checks, both runtimes: the fills
   read through the node, and every loop executes the same instructions (29 with registers renamed) but four. Those,
   on the patched runtime only, are two indexed operators over a `List<T>` or an `IEnumerable<T>` into
   `ToArray`, shared code with the most values live, where the allocator spills one more: 50 instructions and nine
   stack accesses per element against 48 and eight (where `Filled()` runs makes no difference). The analyzer and
   the diagnostics' tests done the same day: `Generators.Tests/` compiles the library's sources with a probe operator
   beside them, each rule broken once (20 tests; `CSL0008`, the generator's own exception, has no source that
   provokes it).
3. A benchmark class over `string` sources. **Done (2026-11-21)**: `WhereString` and `SelectString` (see
   Benchmarks), with the pull changes it led to: `Start()`, `MoveNext` split from `MoveNextUncommon`, `Current` read
   through the chain.

Since then, from the runtime side (`~/Cistern/runtime`, builds in `~/Cistern/jit-compare`):

- `dotnet-fix` (2026-11-22) against `dotnet-patched`: no difference on the `string` `foreach` rows; Tier1 PGO inlines
  `MoveNext`/`Current` into the benchmark's loop for the exact types, so the dead dictionary loads were never there.
- `dotnet-fix2` (nested-struct store aliasing, loop struct-field side effects): Cistern's `Select` `foreach` −13–15%,
  `Where` keeping all −10–15%, half and none kept unchanged; System.Linq's code identical.
- `dotnet-fix3` (fix2 + a bounds check matched through a local's SSA definition): the `RNGCHKFAIL` is gone from the
  `Select` loop; Cistern's loop and System.Linq's `ArraySelectIterator` loop are now both 19 instructions, the same
  loads and stores. A quick run (`--job short`, one process, turbo off, pinned) had `SelectString` `foreach` over an
  array of 100,000 at 219.7 µs against System.Linq's 215.6 µs. The full check (3 launches, cooled, 2–3 processes) is
  not yet done.
- `SimpleEnumerator` made the host of trivial chains (2026-11-23; see "Chain contracts"), with the operators' and the
  array's lifecycle tests (456 tests pass).

Next, in order (2026-11-21: the whole corefx surface before optimisations):

4. `Linqs.Tests` building (phase 7): `Microsoft.DotNet.XUnitExtensions` from the dotnet-eng feed, `TestUtilities`
   (`PlatformDetection`, `TestEnvironment`, `AssertExtensions`) and the suite's missing data files
   (`EnumerableData`, `SkipTakeData`, `EvaluationBehaviorData`), all from corefx unedited; and how its references to
   `IGrouping`, `ILookup`, `IOrderedEnumerable`, `Lookup` and `IQueryable` compile against Cistern (to be settled;
   leaning to Cistern returning System.Linq's own interface types). Until then `dotnet build` of the solution fails,
   on this project alone (248 errors).
5. The surface, operator by operator, as plain push and pull, each checked by its corefx suite. Designed as their first
   operators arrive, as protocol rather than optimisation: sources of several parts (`Concat`, `SelectMany`),
   materialising nodes as the container of the chain above (`OrderBy`, `Reverse`, `GroupBy`), and the push begin and
   end phases (`Prepend`, `Append`, `DefaultIfEmpty`, `Except`/`Intersect`).
6. Requests, one at a time with their first user (see "Not yet designed").

Open, not yet decided:

- `ToArray`: the `List<T>` version ran up to 3.8× System.Linq's time on `string` sources and 3.5–4× its allocation.
  The segmented builder (2026-11-23, `dotnet-fix3`, `BenchmarkDotNet.Artifacts/toarray-segmented-fix3-20261123/`)
  matched System.Linq's allocation, `Where` at 0.44–0.55 / 1.07–1.12 / 0.99–1.09 of its time, `Select` over an array
  or list still 1.4–3.5× (System.Linq presizes there). The sized path (`TryGetSize`, 2026-11-24, `dotnet-fix3`,
  `BenchmarkDotNet.Artifacts/toarray-sized-fix3-20261124/`), `SelectString` `ToArray`, Cistern's time over System.Linq's
  at 10 / 1,000 / 100,000: array 1.28 / 1.39 / 1.00 (was 2.68 / 2.70 / 1.37), list 1.51 / 2.21 / 1.28 (was 2.94 /
  3.45 / 1.59); allocation equal. The list keeps its enumerator where System.Linq reads its span; the array's gap at
  1,000 is read from the listing (Tier1, `dotnet-fix3`): 11 instructions per element against `Fill`'s 7. Loop cloning
  refuses both of `Fill`'s hoists: the delegate's GDV guard (the delegate is a promoted field of the chain, "no class
  handle available for local") and the write's check (the aggregator's index is not the loop's induction variable).
  No library form removes the check safely (a plain `_array[_index++]` is no better; an unchecked write is unsafe for
  a list under a racing writer). Handed to the runtime side 2026-11-24: `~/Cistern/runtime/GDV-CLONE-PROMOTED-DELEGATE.md`
  and `CLONE-INDEX-SECOND-IV.md` (repro `~/Cistern/jit-compare/sized-clone/`). `dotnet-fix4` (2026-11-24) fixed the
  first (the guard is cloned out of the `ArrayNode`/`ListNode` loops; list 1,000 −10%,
  `BenchmarkDotNet.Artifacts/toarray-sized-fix4-20261124/`); the second was declined on the runtime side (2026-11-25,
  too specific and too large), so `ToSizedArray` keeps its check. A `Select` or `Where` directly over an array or a
  list now takes `TryToArray` instead (amended 2026-11-25, above), whose loop is indexed by the source's own index.
  Measured 2026-11-25 (`dotnet-fix4`, turbo off, pinned, one process each,
  `BenchmarkDotNet.Artifacts/toarray-span-fix4-20261125/`), Cistern's time over System.Linq's at 10 / 1,000 / 100,000:
  `SelectString` array 0.91 / 1.01 / 0.89, list 1.00 / 0.98 / 0.89 (was 1.31 / 1.31 / 0.93 and 1.38 / 1.86 / 1.12 on
  the sized path, fix4); `WhereString` (half kept) array 0.30 / 0.98 / 1.09, list 0.29 / 0.86 / 1.08 (was 0.44 /
  1.12 / 0.99 and 0.46 / 1.11 / 1.09 on the segmented builder, fix3). Allocation equal throughout. At 100,000 `Where`'s
  masks are rented (3,125 against the 256 on the stack); its 1.08–1.09 is inside the spread the segmented builder
  showed there (0.99–1.09) and not yet looked into.
  The filter (2026-11-25, same conditions, `BenchmarkDotNet.Artifacts/selectwhere-fix4-20261125/`), Cistern's time
  over System.Linq's at 1 / 1,000, array then list: `SelectWhere` (`int`) 1.15 / 0.47, 0.96 / 0.36;
  `SelectWhereString` 1.00 / 0.63, 0.87 / 0.36. `Where.Select`, still pushed (no span below the `Select`):
  `WhereSelect` 1.67 / 1.21, 1.47 / 1.62; `WhereSelectString` 1.32 / 1.26, 1.20 / 1.47. Allocation at or below
  System.Linq's throughout (120 B against 136–184 B at length 1).
  With `Where` answering `TryGetSpanAndFilter` (same conditions,
  `BenchmarkDotNet.Artifacts/whereselect-fix4-20261125/`): `WhereSelect` 1.17 / 1.06, 1.04 / 0.98; `WhereSelectString`
  0.97 / 0.81, 0.95 / 0.97. System.Linq's own `WhereSelectString` array 1,000 moved 2,091 → 2,407 ns between the two
  runs (same code: placement), so its 0.81 is soft.
  With `TryTo` and the allocator, and `ToList` (2026-11-26, same conditions, AC, 44 → 41 °C, no throttling,
  `BenchmarkDotNet.Artifacts/tolist-fix4-20261126/`), Cistern's time over System.Linq's at 1 / 1,000, array then
  list, `ToArray` then `ToList`: `SelectString` 0.98 / 0.98, 1.16 / 0.97 and 1.01 / 0.99, 1.08 / 1.01;
  `SelectWhereString` 0.97 / 0.52, 0.89 / 0.32 and 0.98 / 0.62, 0.96 / 0.36; `WhereSelectString` 1.04 / 0.82,
  0.99 / 1.00 and 0.97 / 0.91, 0.96 / 0.93; `WhereString` (half kept) 0.96 / 0.93, 1.05 / 0.89 and 0.98 / 0.96,
  1.01 / 0.83. `ToArray` is unchanged within noise, so the `object` return and cast cost nothing measurable.
  `SelectString` over a list at length 1 (52.7 against 45.4 ns) is System.Linq's list iterator being cheaper to set
  up; `WhereString` `ToList` over a list at 1,000 (4,177 against 4,885 ns over an array, same path) is placement
  until repeated. Cistern's `ToList` over its `ToArray` at 1,000: +4% `SelectString`, +22% `SelectWhereString`
  (2,174 against 1,783 ns), not yet looked into (the `List<T>` constructor zeroes its array; `ToArray`'s is
  uninitialised). Allocation within 8 B of System.Linq's, lower over lists.
  The indexed shapes (2026-11-26, same conditions, `ToArray` and `ToList`,
  `BenchmarkDotNet.Artifacts/indexed-fix4-20261126/`, new classes `WhereIdxSelect` and `SelectIdxWhere`, `ToList` rows added to `WhereIdxSelectIdx` and
  `SelectIdxWhereIdx`), Cistern's time over System.Linq's at 1 / 1,000, array then list, `ToArray` then `ToList`:
  `SelectIdxWhere` (span) 0.93 / 0.41, 0.83 / 0.36 and 0.85 / 0.41, 0.87 / 0.33; on the push then, `WhereIdxSelect`
  1.10 / 0.52, 1.15 / 0.44 and 0.90 / 0.43, 0.96 / 0.42; `SelectIdxWhereIdx` 0.99 / 0.39, 0.84 / 0.38 and 0.87 / 0.29,
  0.87 / 0.33; `WhereIdxSelectIdx` 0.88 / 0.44, 0.82 / 0.46 and 0.84 / 0.24, 0.91 / 0.29. System.Linq has no
  iterator for the indexed overloads, hence the margins at 1,000. On the push a list cost 15–24% over an array at
  1,000, and `ToList` grows from empty (8,512 B against System.Linq's `Where.Select` 4,216 B).
  With the indexed filter (second amendment above; `BenchmarkDotNet.Artifacts/indexed-span-fix4-20261126/`, the two
  shapes it moved), Cistern's ns before → after, and the ratio to System.Linq after: `SelectIdxWhereIdx` `ToArray`
  140 → 100 (0.71), 122 → 100 (0.68), 3,373 → 1,812 (0.21), 3,698 → 1,818 (0.19); `ToList` 115 → 118 (0.89),
  118 → 110 (0.80), 2,842 → 1,826 (0.19), 3,473 → 1,854 (0.18). `WhereIdxSelect` `ToArray` 133 → 99 (0.89),
  136 → 100 (0.90), 3,974 → 2,122 (0.25), 4,141 → 2,110 (0.27); `ToList` 111 → 112 (0.86), 121 → 109 (0.86),
  3,241 → 2,050 (0.27), 4,008 → 1,989 (0.21). Array and list now equal; 0.55–0.80 of the hand-coded loops (which
  build a `List<T>` and copy it); `ToList` exact (2,144 B and 4,144 B). The listings of the indexed-filter loops are
  not read yet.
- A pull over a `List<T>` pays one write barrier more than System.Linq's `Where` over a list, inside
  `List<T>.Enumerator`; removing it means reading the list by index with its version check, through the list's private
  `_version` (`UnsafeAccessor`).
- Dead generic-dictionary loads in inlined shared-code chains (`~/Cistern/runtime/DEAD-DICTIONARY-LOADS.md`): gone
  from the `Select` loop on `dotnet-fix2`; the gap they were blamed for was the repeated bounds check, removed in
  `dotnet-fix3`.
- A held reference costs a write barrier per element (`~/Cistern/runtime/HELD-CURRENT-WRITE-BARRIER.md`), with the
  runtime side since 2026-11-23.

## Benchmarks

`Benchmark/Cistern.SystemLinq.Benchmarks.csproj` (BenchmarkDotNet, namespace `Cistern.Benchmarks`: under
`Cistern.SystemLinq` the enclosing namespace's extension methods would take every System.Linq row over), laid out as
ValueLinq's: one folder per benchmark class, one partial file per library (`Benchmark.cs` with data, params and
`SanityCheck`; `Benchmark.Handcoded.cs`; `Benchmark.SystemLinq.cs`; `Benchmark.CisternSystemLinq.cs`), so each file
imports only its own library; every class is registered in `Program.cs`'s sanity list, run before BenchmarkDotNet.

- Classes: `Where`, `Select`, `Where.Select`, `Select.Where`, and the same with the indexed overloads (`WhereIdx`,
  `SelectIdx`, `WhereIdxSelectIdx`, `SelectIdxWhereIdx`), each into `Sum`, `ToArray` and `foreach` (pull); one
  indexed side only, `WhereIdxSelect` and `SelectIdxWhere` (2026-11-26). `ToList` rows (2026-11-26) in the
  `string` classes and the four indexed pairs. `Maths` (`int`), `MathsDouble` and `WhereMaths` (`int` under a
  `Where`), each into `Sum`, `Average`, `Min` and `Max` (2026-11-27); the sanity checks compare an exception's type
  where a row throws (an empty source's `Average`, `Min`, `Max`).
- Chain-building cost: the above at lengths 0 and 1, where building dominates.
- Sources: array, `List<T>`, and an `IEnumerable<T>` from a `yield` method; element type `int` (and one `double` `Sum`
  row). Lengths 10, 1000, 100000 by default, overridable through an environment variable as ValueLinq's
  `CISTERN_LENGTHS`.
- Shared code: `WhereString` (`(x[0] & 1) == 0`, about half kept, into `ToArray` and `foreach`; and `foreach` with
  `x.Length > 3` and `x.Length < 4`, `ForeachNone` and `ForeachAll`, none and every element kept, so the predicate's
  branch is perfectly predicted) and `SelectString`
  (`x => x.Length` into `Sum`, `ToArray` and `foreach`), over the `int` sources' values as strings, made once in setup
  (`StringSourceBenchmark`; `SourceBenchmark<T>` is the generic base, the `int` classes unchanged).
- Baseline is the hand-coded loop; System.Linq alongside. Each case runs in its own process (no `--inProcess`), for the
  reasons in ValueLinq's `CLAUDE.md`.
- Measured on the patched runtime (see "Generator and chain protocol"): the exe run by
  `~/Cistern/jit-compare/dotnet-patched/dotnet`, with `--cli` naming the same `dotnet`, so BenchmarkDotNet builds and
  runs each case on it (the cases report `11.0.1-dev`).

First `string` run, 2026-11-21, patched runtime, Cistern's time over System.Linq's at lengths 10 / 1,000 / 100,000
(`foreach` rows after the pull changes above):

| | Array | List | `yield` |
|---|---|---|---|
| `Select(s => s.Length).Sum()` | 1.06 / 0.51 / 0.61 | 0.86 / 0.40 / 0.47 | 1.04 / 0.78 / 0.77 |
| `Select(…).ToArray()` | 3.04 / 3.15 / 1.50 | 3.23 / 3.77 / 3.38 | 1.29 / 1.18 / 1.66 |
| `Where(…).ToArray()` | 0.56 / 0.90 / 1.53 | 0.59 / 1.01 / 1.55 | 0.82 / 0.84 / 1.37 |
| `Select(…)` foreach | 1.74 / 1.46 / 1.39 | 1.45 / 1.34 / 1.09 | 1.32 / 1.07 / 1.12 |
| `Where(…)` foreach | 1.14 / 0.57 / 0.59 | 1.35 / 0.93 / 0.92 | 1.27 / 1.05 / 0.93 |

Push wins on shared code; `ToArray` loses to its aggregator (see "Order of work", open); pull matched or beat
System.Linq once no level copied a reference (write barriers per element, `Where<string>` over a list 3 → 2,
`Select(string → int)` over an array 1 → 0), but for `Select` over an array (the repeated bounds check, not the dead
dictionary loads: matched on `dotnet-fix3`, see "Order of work"); length 10 is slower throughout (building the chain,
and a larger enumerator: 120–136 B against 48–72 B).

Reading a chain loop's listing on `dotnet-fix2` and later (`~/Cistern/runtime/JIT-STRUCT-FIELD-RANGES.md`): the JIT
now keeps loads of the chain's unmodified fields out of a loop that stores into other parts of the chain, but it tracks
one range of bytes per field of the host (the chain, `_chain`) per loop, the smallest covering every store the loop
makes into it. An invariant field (the array, a delegate, a nested source) laid out between two fields the loop writes
counts as modified and is reloaded every iteration. A chain with mutable state in two places (a `Where`'s and a
`SelectIdx`'s, or an index and a count) can hit it; the CLR's auto layout decides the offsets (references first), so
the source order of the fields does not settle it. In a listing: a load from `[obj + k]` repeated every iteration,
`k` the offset of an invariant field, with stores at offsets on both sides of `k` and none at `k`. Confirm with the
checked JIT (`DOTNET_JitDump=<method>`: the `select(havoc(..., [a:b], ...))` lines after `Computing GcHeap state for
block ..., entry block for loop` give the range, offsets within `_chain`). Not this limit: a reload of state the loop
writes, a chain held in a static, a loop with a call that is not inlined. If it shows up, report it to the runtime side
with the chain's type, the method and the offsets; the fix (a few disjoint ranges per field) was left out until a real
chain needs it.

## The rest of the surface

`SystemLinq/Enumerable.Remaining.cs` forwards every overload of System.Linq's `Enumerable` that Cistern does not yet
implement to `global::System.Linq.Enumerable`, so `Cistern.SystemLinq` has System.Linq's whole surface from the start
and a static call such as `Enumerable.Range(…)` always resolves. It was generated by reflection over .NET 11's
`System.Linq.Enumerable` (234 overloads; the 25 of `Select`, `Where`, `ToArray` and `Sum` already in Cistern left out),
reproducing each signature exactly: the compiler's nullable bytes, tuple element names, `notnull` and other constraints,
`params`, `out` and default values. From here it is only ever shortened: implementing an overload deletes its forward,
and when the file is empty the surface is complete.

## Repository layout

```
Cistern.SystemLinq/
  Cistern.SystemLinq.slnx
  AGENTS.md                        the project's conventions and notes for agents working in it
  SystemLinq/Cistern.SystemLinq.csproj    net11.0, Nullable, AllowUnsafeBlocks, [module: SkipLocalsInit]
    EnumerableNode.cs  Enumerable.*.cs (the public surface: one partial per operator family)
    Enumerable.Remaining.cs (forwards to System.Linq for what is not yet implemented)
    Chain/   IPushEnumerator, IPushFiller, Construct, IPullEnumerator, IPullBuilder, IPullFiller, ErasedRef,
             Enumerator (with EnumeratorBuilder)
    Containers/  ArrayNode, ListNode, EnumeratorNode
    Nodes/   Select, SelectIdx, Where, WhereIdx
    Aggregation/ Sum, Average, Extremum (Min, Max), ToArray, ToSizedArray, ToList, SpanPush, SpanFilter
    Maths/   SIMD, Number (Cistern.ValueLinq's, held to System.Linq's results)
    Corefx/  SegmentedArrayBuilder (corefx's, the range methods removed)
  Tests/Linqs.Tests.csproj         the corefx suites for the implemented operators
  Cistern.SystemLinq.Tests/        what corefx does not cover
  Benchmark/Cistern.SystemLinq.Benchmarks.csproj   see Benchmarks
```

Source files are UTF-8 with BOM; namespace `Cistern.SystemLinq` (internal sub-namespaces `Cistern.SystemLinq.Chain`,
`.Containers`, `.Nodes`, `.Aggregation`).

## Phases

1. **Spike the technical assumptions**, before anything else is built, in a throwaway console project: an abstract
   generic class whose generic virtual methods take `allows ref struct` type arguments, dispatching through a
   `EnumerableNode<T>`-typed field over a hidden source type; a ref struct push chain filled in place through `ErasedRef` fillers
   and run from a container loop; a pull chain built down by ref struct builders and filled up in place inside a heap
   `Enumerator<T, TChain>`. Each must compile and run on net11.0, and the generated code for an `Array → Where →
   Select → Sum` chain is checked (JIT disassembly) for an inlined per-element loop with no virtual or interface call.
   If any part fails, the design is revised before step 2.

   **Done (2026-11-21).** All of it compiles and runs on net11.0 (SDK 11.0.100): the push sum and repeated pulls are
   correct, the pulled enumerator is one `Enumerator<string, Select.Pull<…, Select.Pull<…, Array.Pull<int>>>>`. The one
   change it forced is `IPullBuilder.Build` as a `static abstract` (above). The tier-1 code of `ArrayNode<int>`'s push
   for `Where → Select → Sum` is a single loop with the whole chain inlined, the sum in a register and the `checked` add
   as a `jo`; the only calls per element are the two delegate invokes.
2. **Scaffold.** Solution, library, test and benchmark projects, `AGENTS.md`, `.gitignore`. Build clean on an empty
   library; the benchmark project runs its hand-coded and System.Linq rows from the start.

   **Done (2026-11-21).** The solution builds with no warnings, `Linqs.Tests` also with `-p:SystemLinq=true`; the
   benchmark project's sanity checks pass for all 9 classes (50 rows), and a Dry job runs end to end. Rows are grouped
   by category (`Sum`, `ToArray`, `Foreach`), each with its own hand-coded baseline.
3. **Chain core.** `EnumerableNode<T>`, the five chain interfaces, `ErasedRef`, `Enumerator`, `EnumeratorBuilder`, and the
   aggregator's construct filler (`IConstruct`, `Construct`).

   **Done (2026-11-21).** `Enumerator<T, TChain>` keeps `Current` itself, so it is `default` before the first element
   and after the last whatever the chain's enumerators hold. `Cistern.SystemLinq.Tests/ChainCoreTests.cs` runs a test
   container under up to four test identity operators, push and pull: each node built once per run, independent
   enumerations, early stop, the source and the chain disposed exactly once on completion, early `Dispose` and a throw,
   `Reset`, the non-generic `IEnumerable`.
4. **Containers.** `ArrayNode`, `ListNode`, `EnumeratorNode`, `EnumerableNode.From`. Tests: pull and push over each source, empty and
   non-empty, list mutated mid-enumeration throws, source enumerator disposed on every path (completion, early stop,
   exception).

   **Done (2026-11-21).** The push loops are `for` over the
   array and `foreach` over the list and the enumerable, so the source enumerator is released before `GetResult`.
   `Cistern.SystemLinq.Tests/ContainerTests.cs` covers the above plus the lazy open, a covariant array
   (`string[]` as `IEnumerable<object>`) and each container under test operators; 77 tests pass.
5. **Select and Where**, both overloads each, push and pull.

   **Done (2026-11-21).** `Nodes/Select.cs`, `SelectIdx.cs`, `Where.cs`, `WhereIdx.cs`, each a static class holding
   `Node`, `Push`, `PushFiller`, `Pull`, `PullFiller` and `PullBuilder`; the public overloads in `Enumerable.Select.cs`
   and `Enumerable.Where.cs`. Their element type parameters are `TSource`/`T`, as `TResult` is the chain methods'
   own.
   `Cistern.SystemLinq.Tests/OperatorTests.cs`: each overload over each source, pulled and pushed; a stacked
   `Where → WhereIdx → SelectIdx → Where → Select` checking every index; argument checks and their parameter names;
   deferral; the selector run once per element; early stop; disposal when a delegate throws. 130 tests pass.
   The Cistern `Foreach` benchmark rows are in. A ShortRun on AC power at length 1000 (indicative only), Cistern's
   time over System.Linq's: one indexed `Select` 0.73 (array), 0.90 (list), 1.01 (enumerable); `WhereIdx → SelectIdx`
   0.46, 0.46, 0.66. A list costs Cistern noticeably more than an array (its version check, and the first-`MoveNext`
   test in `ListNode.Pull`), to revisit later.
6. **ToArray and Sum**, all overloads.

   **Done (2026-11-21).** `Aggregation/ToArray.cs` (a `List<T>`, `[]` when empty) and
   `Aggregation/Sum.cs` (`Sum<T, TAccumulator>`, `SumNullable<T, TAccumulator>`, checked addition, the result converted
   back with `CreateTruncating` as System.Linq's is); `Enumerable.ToArray.cs` and `Enumerable.Sum.cs` with all 20 `Sum`
   overloads. An aggregator with no arguments is filled through `Construct<TPush>` (`IConstruct<TSelf>`), beside the
   one taking arguments. The selector forms are a `Select` node pushed into `Sum`. `Cistern.SystemLinq.Tests/AggregationTests.cs`: every overload over each source at lengths around the buffer's
   growth points, nulls skipped, empty sums zero and non-null, checked overflow (also through a chain, and the source
   disposed), floating point not throwing, `float` accumulated in `double`, the selector run once per element, the
   shared empty array, argument names. 264 tests pass. The Cistern `Sum` and `ToArray` benchmark rows are in (75 rows,
   all passing their sanity checks).
7. **Corefx tests.** The whole of dotnet/runtime's System.Linq test suite (`src/libraries/System.Linq/tests`, the 76 files
   its project compiles), and the corefx support code it uses, taken from corefx itself, never from ValueLinq, whose suite
   was edited for its own aims; this one aims at 100% compatibility. Calls to operators Cistern does not yet implement
   reach System.Linq through the stubs (see "The rest of the surface"). The files' namespace becomes `Linqs.Tests`
   rather than `System.Linq.Tests`, so System.Linq's extension methods are not in scope through the enclosing namespace.

   There are no skips but one: `Select_GetEnumeratorCalledTwice_DifferentInstancesReturned` and
   `Where_GetEnumeratorReturnsUniqueInstances` pin System.Linq handing out the query as its own first enumerator, which
   saves it an allocation; a Cistern node cannot save it (the enumerator's type is known only once the chain is built),
   and matching the identity alone would cost a virtual call per element. A test pinning an optimisation's observable
   behaviour is not skipped: it fails until the pipeline does it. A test that pins only mechanism, which members of the
   source are touched rather than what a caller can rely on ("Chain protocol"), is skipped the same way with its reason,
   once a request gives what it stands for another way (`ToArray_TouchCountWithICollection` and
   `ToArray_UseCopyToWithICollection`, once `ToArray` is sized and filled in O(1) without `Count` or `CopyTo`), so a
   failing test always means work not yet done.

   **In progress.** The four suites of the implemented operators ran first (1546 of 1550 passing). All 76 files from
   `2c1aa9e5a750a5f719649ab5da18c691550b84cd` are now in `Tests/`, but the corefx support code they need is not:
   `PlatformDetection`, `TestEnvironment` and `AssertExtensions` from the runtime's `TestUtilities`, and the
   `Microsoft.DotNet.XUnitExtensions` package (`ConditionalFact`, `OuterLoop`, …), published only on the dotnet-eng feed.
   Until it is, `Linqs.Tests` does not build. Still to be settled: how the suite's references to System.Linq's other
   types (`IGrouping`, `ILookup`, `IOrderedEnumerable`, `Lookup`, and `IQueryable` in two files) compile against Cistern.
8. **Own tests** (`Cistern.SystemLinq.Tests`): chain build is one pass (each node's `CreateViaPush`/`CreateViaPull`
   called exactly once per run, counted through a test node), repeated enumeration is independent, selector call counts
   per element, push and pull agree for every combination of source × operator chain up to a few levels.
9. **Benchmarks** (see Benchmarks): the Cistern rows of each class are added as its operators land in steps 5 and 6,
   and a full run records the first pass's baseline.

## Out of scope for this pass

Requests on the chain (count, `CopyTo`, `ElementAt`, skip and take, span access); span
batches; answering an aggregation without pushing; `IList<T>`/`ICollection<T>`/`IReadOnlyList<T>` and other
container special cases beyond array and `List<T>`; the source generator (designed, see "Generator and chain
protocol"); implementing `IList<T>`/`ICollection<T>` on the returned nodes
(`TryGetNonEnumeratedCount` will return false); every operator other than the four (forwarded to System.Linq).

## Decisions

- `EnumerableNode<T>` is internal.
- Pull enumerators are plain structs held as the field of one heap `Enumerator<T, TChain>` (or `SimpleEnumerator<T,
  TChain>` for a chain that keeps its lifecycle by itself), built in place through a
  ref struct builder chain (down, defining the type) and filler chain (up, filling the fields); push chains are ref
  structs filled in place through their fillers.
- `List<T>` is pushed and pulled through its enumerator, so a list mutated mid-run throws. This is the baseline only:
  System.Linq is not consistent here (several of its optimisations read a list through its span or by index and do not
  throw); an optimisation pass is free on this as on any mechanism ("Chain protocol"), not bound to match it.
- The library forwards what it does not yet implement to System.Linq (`Enumerable.Remaining.cs`). The test project is
  corefx's suite and corefx's support code, skipping the enumerator-identity pair and tests that pin only mechanism; a
  test an optimisation would make pass fails until the pipeline does it.
- Operators hold their delegates, not a struct over them (considered and rejected 2026-11-27). A selector or predicate
  struct (`Select.Node<TSource, T, TSelector>`, the index counted inside the indexed struct, as a counter outside it
  under `checked` could not be removed from the plain one) would fold `Select`/`SelectIdx` and `Where`/`WhereIdx` into
  one node each. The span path would only gain if the struct types reached it: `TryTo<TFilter>`, a generic virtual on
  `EnumerableNode<T>`, and the only generic methods allowed on it are the chain builds. Kept behind the plain
  virtuals' `Delegate?`, the struct is a wrapper the `TryTo` switches unwrap again, and in shared code on the stock
  runtime it costs a call per level per element; what is left is shared code, not speed. The same rule rules out
  `span.Select(f).Select(g)` on the span path: the lower `Select` would have to produce the upper's element type, a
  type parameter its `TryTo` does not have, so it stays on the sized push.
