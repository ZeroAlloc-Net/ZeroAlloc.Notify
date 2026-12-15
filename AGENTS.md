# AGENTS.md: ZeroAlloc.Notify

Source-generated, awaitable `INotifyPropertyChanged` for .NET. Two packages ship: `ZeroAlloc.Notify`
(runtime types, bundles the generator) and `ZeroAlloc.Notify.Generator` (the Roslyn incremental
generator, `netstandard2.0`). `samples/` and `benchmarks/` do not ship.

## Product-line standards

This repository is part of a .NET product line. Read the [product-line standards](https://github.com/MarcelRoozekrans/product-line/blob/main/standards.md) before changing anything: they hold the rules for every product, including how to build (a failing test first, the cause before a fix, build and test output before calling work done) and what may appear in commits, pull requests and issues. Build sessions do not use superpowers. This file adds what is specific to this repository.

## Layout

- `src/ZeroAlloc.Notify.Generator` emits all plumbing; `Writers/NotifyWriter.cs` writes the output.
  The main package carries the generator DLL under `analyzers/dotnet/cs` through a custom target in its
  csproj, so a generator change needs a rebuild of both projects.
- Generator tests compare output with Verify snapshots in `tests/ZeroAlloc.Notify.Tests/Snapshots/`
  (`*.verified.cs`). A generator output change means updating the snapshots in the same PR; review the
  diff, do not accept blindly.
- `samples/ZeroAlloc.Notify.AotSmoke` is a NativeAOT app (`net11.0`) that CI publishes and runs.

## Build and test

Prerequisites: the SDK pinned in `global.json` (11.0.100, roll forward to latest feature), plus the
.NET 10 runtime. The runtime library and the tests target `net10.0` and `net11.0`, and each test
framework needs its own runtime. Warnings are errors, including RS0016 and RS0017.

CI job `build` in `.github/workflows/ci.yml`:

```bash
VERSION="$(jq -r '."."' .release-please-manifest.json)-ci.1"
dotnet restore
dotnet build --no-restore -c Release -p:Version=$VERSION
dotnet test --no-build -c Release --collect "XPlat Code Coverage" --settings coverage.runsettings --results-directory TestResults
dotnet pack src/ZeroAlloc.Notify/ZeroAlloc.Notify.csproj --no-build -c Release -p:PackageVersion=$VERSION -o ./artifacts
```

`$VERSION` is the manifest version plus a `-ci.<run number>` suffix, set by the first command of the block (CI uses `github.run_number`). It must be passed to the build too:
`dotnet pack` fails with ZAVERSION001 or ZAVERSION002 otherwise. The same job packs the Generator
project the same way and gates coverage at 80 percent line coverage.

CI job `aot-smoke`:

```bash
dotnet publish samples/ZeroAlloc.Notify.AotSmoke/ZeroAlloc.Notify.AotSmoke.csproj -r linux-x64 -c Release -o ./aot-out
timeout --kill-after=10s 120s ./aot-out/ZeroAlloc.Notify.AotSmoke
```

CI job `api-compat` calls the shared workflow in ZeroAlloc-Net/.github.

CI job `sdk10-consumer` needs a 10.0.1xx SDK; `tests/ZeroAlloc.Notify.Sdk10Smoke/global.json` pins
10.0.100 with `rollForward: latestPatch`, so a newer band cannot stand in for it. It builds and runs a
consumer of the packed package with Roslyn 5.0:

```bash
unset v; r=$(od -An -N4 -tx4 /dev/urandom | tr -d " ") && [ -n "$r" ] && v=9.9.9-local.sha$(git rev-parse --short HEAD).$(date +%s).r$r
dotnet pack src/ZeroAlloc.Notify -c Release -o artifacts -p:Version="${v:?no random suffix}"
cd tests/ZeroAlloc.Notify.Sdk10Smoke/Consumer
dotnet run -c Release -p:ZeroAllocNotifyVersion="${v:?no random suffix}"
```

Each step stops when the random suffix cannot be generated. Runs in one checkout share its `obj/` and
`bin/` folders, so they must not overlap: give each concurrent run its own worktree. `CS9057` is an
error in the consumer, so a generator from any package in its graph that this SDK skips fails it.

CI job `roslyn-floor` calls the shared `roslyn-floor.yml` from ZeroAlloc-Net/.github: it packs the
solution and fails when a packed DLL references Roslyn above 5.0.0.

Fast inner loop, verified locally:

```bash
dotnet build -c Release -p:Version=1.2.3
dotnet test --no-build -c Release -f net11.0
dotnet test --no-build -c Release -f net10.0 --filter "FullyQualifiedName~AllocationTests"
```

## Conventions and gotchas
- The generator references `Microsoft.CodeAnalysis.CSharp` 5.0.0, the compiler of SDK band 10.0.1xx, the
  oldest supported SDK. A compiler older than the Roslyn it references skips it with `CS9057`, and
  nothing is generated. The shared Renovate preset holds it below 5.1. If a newer Roslyn API is needed,
  change the code; raise the floor only together with the minimum SDK. Test projects may use a newer
  Roslyn.

- Public API is tracked: every public change goes into `src/ZeroAlloc.Notify/PublicAPI.Unshipped.txt`,
  and a new or changed ZAN diagnostic into `AnalyzerReleases.Unshipped.md` in the Generator project. The
  Shipped files are moved by the release workflow, never by hand.
- The runtime library enables AOT analyzers on the concrete targets (`IsAotCompatible`), so reflection
  in `src/ZeroAlloc.Notify` fails the build.
- Allocation budgets are pinned by `AllocationTests`: 0 B per change, with and without subscribers, for
  reference-type properties and value types that `PropertyValue.From` stores inline, with synchronous
  handlers. The property event args are `readonly struct`s whose values are `PropertyValue`s, which keep
  a value type of up to 16 bytes without references inline. A struct larger than 16 bytes, or one that
  contains references, takes the boxed fallback and is outside the 0 B budget. A change to the setter
  hot path must keep 0 B for the inline and reference cases.
- Generator code must stay incremental-cache friendly: model types are equatable (`EquatableArray`,
  `LocationInfo`), and `IncrementalCachingTests` guards it. Do not put `ISymbol` or `SyntaxNode` in a
  pipeline model.
- Test code compiles generator input against a per-framework reference set
  (`Basic.Reference.Assemblies.Net100`, `Net110`); a new target framework needs a matching
  reference package.

<!-- org-core:start sha256=8faf417fa86f11bd8ad9bc98dfa4683fba44e440291e84c6cb9b0ec3ca0c0e7e (generated from docker-nuc scripts/agents-md/org-core-zeroalloc.md; do not edit here) -->
## Org rules

These rules hold in every ZeroAlloc-Net repo. Each library makes two promises: it works under
NativeAOT and trimming, and its hot path allocates nothing. The 2026-10-11 sweep found 16 of 28 repos
allocating on the hot path, most with docs claiming 0 B.

### Hot path

The operation a consumer runs repeatedly: `Send`, a cache hit, `Validate`, `Map`, `Serialize`, a
resilience call, a state transition, an append, a worker poll, including the idle poll. Startup and
registration are not hot path. For a source generator, the hot path is the code it emits: judge the
snapshots and the generated output.

### Allocation traps the sweep found

| Pattern | Instead |
|---|---|
| `async ValueTask` that only awaits and returns | `return new ValueTask<T>(inner.XAsync(ct));` when the method only forwards a `Task<T>` (return a forwarded `ValueTask<T>` directly). The wrapper stores a synchronous throw in the returned task; the direct return lets it, and the cancellation status of the callee, reach the caller. Keep the `async` wrapper when callers depend on either |
| `Task.WhenAll` over tasks that already completed | skip the await only when every task has `IsCompletedSuccessfully` (`Status == TaskStatus.RanToCompletion` on `netstandard2.0`); otherwise `await Task.WhenAll`, which also reports faults of completed tasks |
| `TagList` or log `params object[]` built before `Enabled`/`IsEnabled` | check first, or `LoggerMessage.Define` |
| event args allocated before checking for subscribers | copy the handler to a local, check, then allocate |
| `new Serializer()` / `new Utf8JsonWriter()` per call | cache stateless instances, reuse writers with `Reset` |
| `GetString()` / `ToString()` round-trips in JSON converters | parse and format through spans |
| `ToArray()` / `ToList()` copies between layers | pass `ReadOnlyMemory<T>` or spans, copy once at most |
| LINQ in emitted code | emit `for` loops |
| `yield` iterator behind a public `GetEnumerator` | public struct enumerator, from the first release |
| `Enum.IsDefined(typeof(E), v)` with a boxed value, `decimal.GetBits(v)` to read the scale | `Enum.IsDefined<E>(v)` when `v` has type `E` (.NET 5 or later, so not on .NET Framework, `netstandard2.0`, `netstandard2.1` or .NET Core 3.1); `v.Scale` for a scale read only (.NET 7 or later, never for the coefficient or sign). Keep the old call on older targets |
| configuration parsed or read per call | parse once and cache |
| an `AsyncLocal` write per call | pass state explicitly |
| a capturing lambda or method-group delegate per call | cache the delegate in a field, or a static lambda |
| a per-key object that is never removed | remove on release; otherwise it is a leak |

Inherent allocations are fine when documented: the consumer's own result, an exception on a failure
path, a one-time cache fill.

### Tests and benchmarks

- Every hot path has an allocation gate test (`AllocationGate` from ZeroAlloc.TestHelpers) that measures
  the whole public call, including any state setup.
- Budgets are exact. If a path allocates, assert that number and comment what it is.
- Test the generated code, not a hand-written stand-in, and cover every shape: each attribute, nested
  collections, and the asynchronous case with a fake that returns pending tasks.
- Benchmarks run in CI through the shared `benchmark-smoke.yml` and target the library's LTS
  frameworks. The benchmark body allocates nothing besides the library itself. Run locally with
  `--inProcess`.
- Publish exact allocations and same-run ratios against a `Baseline`, never absolute timings. Run with
  `--launchCount 3`, pin CPUs with `taskset`, give the spread, and label every table.

### NativeAOT and trimming

- Packable runtime projects, and projects consumers publish, set `IsAotCompatible=true` on modern
  target frameworks. Analyzers and source generators target `netstandard2.0`.
- No reflection or runtime code generation on a supported path. An opt-in reflection fallback carries
  honest `[RequiresUnreferencedCode]` / `[RequiresDynamicCode]`. Every suppression must be true;
  remove dead ones.
- The AOT smoke sample publishes with `TreatWarningsAsErrors=true`. If a third-party warning really
  blocks it, use a narrow, justified suppression for that warning. `WarningsNotAsErrors` selects codes,
  not assemblies, so it would also downgrade the same warning from generated code.
- The smoke runs the hot path of every package in the repo. A package without a smoke has unknown AOT
  status. Adapters run against real services in CI service containers; publish-only is a last resort.
  App and template smokes make authenticated requests.

### Docs and shipping

- Docs match measurements. After a hot-path change, re-measure and update `docs/performance.md` and the
  README. Never write "0 B" without a test that asserts it.
- New public API is `feat:`, even for a performance change. Public API changes are additive: never add
  an optional parameter to a shipped signature. A breaking end state goes in a `next-major` issue.
- A behaviour change gets a `## Behaviour change` section in the PR body.
- Conventional Commits with release-please. Subjects start lowercase, body lines stay within 100
  characters, and a body never contains nested parentheses: release-please drops the whole commit.
- Local packs use `9.9.9-local.<sha>`. After a release, verify the package on NuGet.
- Fix review findings in the PR; file an issue only for what cannot go in it.

Full rules, template wiring lessons and the reasons behind each rule: https://github.com/ZeroAlloc-Net/.github/blob/main/AGENTS.md
<!-- org-core:end -->
