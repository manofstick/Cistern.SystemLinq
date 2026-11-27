# Cistern.SystemLinq

LINQ to Objects with System.Linq's public surface (`IEnumerable<T>` in, `IEnumerable<T>`, arrays and scalars out, no
value type exposed), run internally through struct chains built per query run. `using Cistern.SystemLinq;` in place of
`using System.Linq;` is the whole migration. The design, the current pass's scope and its phases are in `PLAN.md`; the
chain machinery is borrowed from `../Cistern.ValueLinq`, whose `CLAUDE.md` explains it at length.

Every project targets `net11.0` (set in `Directory.Build.props`, which also turns `ImplicitUsings` off: the implicit
usings include `System.Linq`, whose extension methods are ambiguous with this library's).

## Projects

- `SystemLinq/Cistern.SystemLinq.csproj`: the library. `[module: SkipLocalsInit]`; internals visible to
  `Cistern.SystemLinq.Tests` only. `Enumerable.Remaining.cs` forwards every System.Linq overload not yet implemented to
  `global::System.Linq.Enumerable`; implementing an overload deletes its forward, nothing is ever added to the file,
  and the surface is complete when it is empty.
- `Generators/Cistern.SystemLinq.Generators.csproj`: a netstandard2.0 incremental generator, referenced by the library
  as an analyzer. It writes each `[Operator]`'s plumbing (`PLAN.md`, "Generator and chain protocol"); an operator's
  file holds only what is written by hand. `-p:EmitCompilerGeneratedFiles=true` writes the output under `obj/`.
- `Generators.Tests/Cistern.SystemLinq.Generators.Tests.csproj`: the generator's and analyzer's diagnostics, each rule
  broken once in a probe operator compiled in memory beside the library's own sources (read from `SystemLinq/`), so a
  rule's test and the library's clean build are one check.
- `Tests/Linqs.Tests.csproj`: dotnet/runtime's whole System.Linq test suite (`src/libraries/System.Linq/tests` at
  `2c1aa9e5a750a5f719649ab5da18c691550b84cd`), in namespace `Linqs.Tests`, with `using System;` added and
  `using Cistern.SystemLinq;` under `#if CISTERN_SYSTEMLINQ` (`using System.Linq;` otherwise). Its support code comes from
  corefx too, never from ValueLinq (whose suite was edited for its own aims). `-p:SystemLinq=true` builds it against
  System.Linq instead (outputs under `bin/System`, `obj/System`). The skips are the enumerator-identity pair and the
  tests that pin only mechanism, not semantics (see `PLAN.md`, phase 7), each carrying
  `[Fact(Skip = "CISTERN.SYSTEMLINQ: …")]` under `#if CISTERN_SYSTEMLINQ` and its upstream attribute in the `#else`; a
  test that only an optimisation not yet made would pass is left failing. No test of our
  own goes in it; the upstream files are otherwise unedited. The support code is not in place yet, so it does not build.
- `Cistern.SystemLinq.Tests`: what the corefx suite does not cover (chain building, disposal, push and pull agreeing).
- `Benchmark/Cistern.SystemLinq.Benchmarks.csproj`: BenchmarkDotNet.

## Namespaces

No project other than the library puts code under the `Cistern.SystemLinq` namespace: code in a namespace sees the
extension methods of every enclosing namespace before any `using`, so a System.Linq row or a test written under
`Cistern.SystemLinq.*` would silently call Cistern's operators. The benchmarks are in `Cistern.Benchmarks`, the
imported suite in `Linqs.Tests`.

## Benchmarks

- Each class is a folder of partial files, one per library, so each file imports only its own LINQ: `Benchmark.cs`
  (params and `SanityCheck`), `Benchmark.Handcoded.cs` (the baseline: the loop a programmer would write for the
  container in hand), `Benchmark.SystemLinq.cs`, `Benchmark.CisternSystemLinq.cs`. Rows are grouped by category
  (`Sum`, `ToArray`, `Foreach`), each with its own hand-coded baseline. Data, lengths and containers come from
  `SourceBenchmark`.
- Every class's `SanityCheck` is called from `Program.cs` before BenchmarkDotNet runs, checking each row against the
  hand-coded one over every container and several lengths, so a new row is added there too.
- `CISTERN_LENGTHS` (comma-separated) replaces the default lengths 10, 1000, 100000; `0,1` measures the cost of
  building the chain. `CISTERN_CONTAINERS` (comma-separated `Array`, `List`, `Enumerable`) does the same for the
  containers, so with a method filter one process can run a single case.
- Run the exe from inside the repository (BenchmarkDotNet finds the project by searching upward), and keep each case
  in a process of its own (no `--inProcess` for a measurement).
- Measurements are on the patched runtime, the project's target (`PLAN.md`, "Generator and chain protocol"): run the
  exe with `~/Cistern/jit-compare/dotnet-patched/dotnet` and pass the same path as `--cli`, so every case builds and
  runs on it (each reports `11.0.1-dev`). Development and debugging are on the stock runtime.

## Conventions

- Source files are UTF-8 with BOM.
- A comment says only what a reader could not work out from the code or from a library used as intended.
- A public `Enumerable` method checks its arguments and runs the pipeline, nothing else; a shortcut such as reading an
  `ICollection<T>`'s `Count` and `CopyTo` belongs inside the pipeline, never in the public method.
- An optimisation pays on a single call. The library holds no state shared between calls (no static cache, no
  last-seen type, no remembered answer).
- The null-forgiving `!` is acceptable where only a code change would silence a nullable warning. No
  `#nullable disable` or pragmas.
