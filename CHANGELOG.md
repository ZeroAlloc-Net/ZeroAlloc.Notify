# Changelog

## [2.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v2.0.2...v2.0.3) (2026-12-30)


### Performance Improvements

* skip the async state machine in generated setters ([#346](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/346)) ([62e2f7e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/62e2f7e3c1df31d3fb9c8c6170a922172ea19606))

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v2.0.1...v2.0.2) (2026-11-23)


### Bug Fixes

* depend on ZeroAlloc.AsyncEvents 1.2.2, which loads on SDK 10.0.1xx ([#333](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/333)) ([8e092ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/8e092ed69d5ea702b03764d93a6eb678f4cf5ec4))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v2.0.0...v2.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#329](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/329)) ([1eaeaf8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1eaeaf834a9baa2475be720dbdb600f29a78285f))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.3.1...v2.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* netstandard2.0 and net8.0 assets are no longer shipped; AsyncPropertyChangedEventArgs and AsyncPropertyChangingEventArgs are readonly structs whose OldValue and NewValue are PropertyValue instead of object, read with As<T> or TryGet<T>; the generated RaisePropertyChangedAsync and RaisePropertyChangingAsync are generic over the value type; ZAN001, ZAN004, ZAN005 and ZAN006 are errors instead of warnings. See the Behaviour change section of the release notes for the migration steps.

### Features

* format a PropertyValue with the format string and provider of the caller ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))
* make the property event args allocation-free with readonly struct args and PropertyValue ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))
* target net10.0 and net11.0, drop netstandard2.0 and net8.0 ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))


### Bug Fixes

* report ZAN001 as an error when a containing type of a Notify class is not partial ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))
* report ZAN004 as an error when a Notify class is not partial ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))
* report ZAN005 as an error when a Notify attribute is on a record ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))
* report ZAN006 as an error for an ObservableProperty field in a class without a Notify attribute ([1e968a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/1e968a083e881873d3817ed8c0158a3afb21ffce))

## [1.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.3.0...v1.3.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#315](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/315)) ([4086b99](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/4086b9928934913b08cee8d4341dce9f3ee920b4))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.14...v1.3.0) (2026-11-11)


### Features

* add net11.0 target ([#297](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/297)) ([ea843e2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/ea843e21d9a6271e60b308b8c515ad593d23f412))


### Documentation

* add context7.json to claim the library on Context7 ([#296](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/296)) ([7621812](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/7621812461c8a35cfa2ffbfbf0900f9fe53bda5f))

## [1.2.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.13...v1.2.14) (2026-10-22)


### Documentation

* re-measure benchmarks on net8 and net10, gate parallel dispatch ([#273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/273)) ([79a4007](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/79a4007ef766ded01c386c2385f3c6ea5c2d946a))

## [1.2.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.12...v1.2.13) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/253)) ([6111eac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/6111eacbba6d3e5ce81358b1d94d0b55ad940263))

## [1.2.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.11...v1.2.12) (2026-10-15)


### Documentation

* replace stub samples and fix the README example ([#247](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/247)) ([193c7b5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/193c7b5e7a86d17f6fd1510ef6a9f111649bf147))

## [1.2.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.10...v1.2.11) (2026-10-12)


### Refactoring

* remove dead HLQ003 pragma from InterfaceTests ([#242](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/242)) ([f520007](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/f5200070945ea1c14629967ec982c549affb239d))

## [1.2.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.9...v1.2.10) (2026-10-11)


### Performance

* skip event args allocation when a change has no subscribers ([#238](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/238)) ([d0e3c32](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/d0e3c32361c06b661f3d6d25cf75792096ec276e)), closes [#236](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/236)

## [1.2.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.8...v1.2.9) (2026-09-30)


### Bug Fixes

* compare the class model by value so unchanged classes are not regenerated on every edit ([0ba0ac1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0ba0ac1780fa744e65109148c1bb7cb63d208b75))
* generate nested and generic classes into the real class ([0ba0ac1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0ba0ac1780fa744e65109148c1bb7cb63d208b75))
* name generated files after the class's namespace, containing types and arity, and stop merging same-named classes ([0ba0ac1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0ba0ac1780fa744e65109148c1bb7cb63d208b75))
* report classes whose names differ only in case instead of stopping the generator ([0ba0ac1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0ba0ac1780fa744e65109148c1bb7cb63d208b75))
* warn when Notify attributes are used where nothing can be generated ([#222](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/222)) ([035f6fc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/035f6fcaa865a348b1974da5e3b0210a0db20642)), closes [#220](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/220)

## [1.2.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.7...v1.2.8) (2026-09-28)


### Bug Fixes

* mark released public api as shipped and automate the move ([#211](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/211)) ([bb27c9c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/bb27c9cfdb3a571a4ebe90409f64761709051389))


### Tests

* cover value types in the AOT smoke ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/213)) ([eff654d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/eff654d672f85e5f410cf10efe0347a2466512da))

## [1.2.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.6...v1.2.7) (2026-09-20)


### Bug Fixes

* pack every src package instead of a hardcoded list ([#190](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/190)) ([fe68fa5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/fe68fa54d6219109dadeb8467c218464e1c432da))

## [1.2.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.5...v1.2.6) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#186](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/186)) ([ee93f2c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/ee93f2c4a7cabbd4c4e943937d9c07be5806f746))

## [1.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.4...v1.2.5) (2026-09-20)


### Bug Fixes

* declare current sibling package versions ([#182](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/182)) ([2bbbf04](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/2bbbf0455283f560d02cc82f92c1848a3157c5e1))

## [1.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.3...v1.2.4) (2026-09-19)


### Bug Fixes

* **ci:** stamp the assembly version when publishing from a manifest ([#176](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/176)) ([2a612fd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/2a612fd42027341b02a52209ad1e720c7c4d298e))

## [1.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.2...v1.2.3) (2026-08-07)


### Bug Fixes

* **ci:** remove the duplicate release workflow ([#114](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/114)) ([46223f3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/46223f34b675ed669c4e1046d940cb4f4f2dfb0a))

## [1.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.1...v1.2.2) (2026-05-13)


### Documentation

* **performance:** refresh 4-way comparison + add BENCH sentinels ([#59](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/59)) ([503b306](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/503b306b5ea9b4613ae4b24071fe89e5432a38f3))

## [1.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.2.0...v1.2.1) (2026-05-12)


### Bug Fixes

* **readme:** absolute GitHub URLs so nuget.org links resolve ([#54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/54)) ([ccaa02e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/ccaa02e8f65086e01b2497f7215fc46f7126b5d9))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.1.1...v1.2.0) (2026-05-03)


### Features

* add notify attribute definitions ([58220bd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/58220bd51d0614347b6aa62db4b526cf8acce046))
* add NotifyGenerator with all four async notify interfaces ([11d4c5e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/11d4c5e8c559beb27384ad40482766ca8013578c))
* add OldValue and NewValue to AsyncPropertyChangedEventArgs ([dd6796a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/dd6796a47ecb76e036ca6c91b6094908ad25b4bd))
* add OldValue and NewValue to AsyncPropertyChangingEventArgs ([6428def](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/6428def25b58d3d80e413f0c59cfbb1e29f0e7a8))
* bundle source generator into ZeroAlloc.Notify package ([971f2cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/971f2cb9ecda322e9d1cae9a197ee98b1b6ecef7))
* bundle source generator into ZeroAlloc.Notify package ([97bbaa6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/97bbaa68d54da6cc236caba4e60b57a423c2b772))
* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#43](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/43)) ([64c1f74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/64c1f7400331560e418687a6db1d48330379bf58))
* pass OldValue and NewValue through generator to property event args ([97e63f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/97e63f217fdcbf3ee26ece91969c73badb184cd5))


### Bug Fixes

* add frontmatter with slug: / to getting-started for root URL ([2244813](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/22448135578f924357b6e6214da3833b044bc81c))
* pack generator DLL under analyzers/dotnet/cs ([baabb5a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/baabb5a8ae2a458e88000622404638d868c7de7d))
* pack generator DLL under analyzers/dotnet/cs ([f2dde99](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/f2dde993175b724dafd7969c25e3dc627d9a6973))
* replace out-of-docs relative link in performance.md with inline code ([3bb1531](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/3bb15310828a121c533398ccdf6f280b649d003c))
* respect field-level InvokeSequentially in SetXxxAsync; add snapshot test ([6475907](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/64759073c1d2c01cb3a82551ccdb55e7ff84c3ec))


### Performance

* add CommunityToolkitViewModel for benchmark comparison ([14338a6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/14338a69fe6df0da85e2778feeacc440e52548a3))
* add FodyViewModel for benchmark comparison ([c4a5b7d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/c4a5b7d3f4fa50f2dc51e0d9fa287e2d1c4c2d52))
* add INPC framework comparison benchmarks ([e5b8642](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/e5b86425418c6f7818c664acbc8742050fc8c05d))
* extend benchmark with CommunityToolkit.Mvvm and PropertyChanged.Fody comparisons ([6a8351d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/6a8351d863025b6e155117f3d4c7bbeac9c287ca))
* update benchmark tables with real 4-way comparison results ([3fc3814](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/3fc381490c2d790588c268116f0b8c8de5b0ecb3))


### Refactoring

* update generator to emit ZeroAlloc.Notify namespace for interfaces and event args ([db7e8a7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/db7e8a7e0a6ac376b32dbb0fe506f5e14a40f75c))


### Documentation

* add GitHub Sponsors badge to README ([0cc72f7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0cc72f71da9e85f25d9aab6a87215245154f53d2))
* add GitHub Sponsors badge to README ([13329a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/13329a2f1f290d8a80c5940da94ea01f5cab7d48))
* add missing documentation pages and sample directory stubs ([e7ecdc0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/e7ecdc054b6957b4bda2ef7fab839cbca5526436))
* add pre-existing getting-started, observable-properties, async-notifications pages ([4376759](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/4376759465c41ea3db5f3ab877da6c72dcc28731))
* add publication design doc ([30e873c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/30e873cee03444caba5f2720ddb05bac1a27a9f9))
* add publication implementation plan ([aa58d38](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/aa58d388d3d8861507add4bbbffe3cf837e7a657))
* correct allocation claims to reflect real benchmark results ([0f7e5d3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/0f7e5d339c375851d5827142d95398acb4974199))
* fix API examples to match actual implementation (remove partial method pattern, fix event args properties, correct validation API) ([5c22964](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/5c229646f0a5eaf206ba620329403fff55eff331))
* **readme:** standardize 5-badge set ([305f4d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/305f4d533baabe73ce2a77f6a3db0d5500f2ac8b))
* **readme:** standardize 5-badge set (NuGet/Build/License/AOT/Sponsors) ([773f8b5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/773f8b551efc8d39d06ae623a703c928fdf09d2c))
* update install instructions for bundled generator ([902e5e4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/902e5e4237c1ffda5b5d2d36d899401d4598b873))


### Tests

* add end-to-end integration tests for ZeroAlloc.Notify ([3af1283](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/3af1283b5ebd09d239fbfa726e0f4b505ad4b0d1))
* add failing tests for OldValue/NewValue on property event args ([cf77d36](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/cf77d36e5f611e376eb5861b3edf781241e246f8))
* add InterfaceTests and EventArgsTests for moved types ([94ba427](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/94ba427a4a45ba0e38bc0aa864c047c0de85f683))
* update snapshots for OldValue/NewValue generator output ([de343f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/de343f276abbf6d2293ba380c0c560273a0fbf1a))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.0.1...v1.1.0) (2026-05-01)


### Features

* bundle source generator into ZeroAlloc.Notify package ([971f2cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/971f2cb9ecda322e9d1cae9a197ee98b1b6ecef7))
* bundle source generator into ZeroAlloc.Notify package ([97bbaa6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/97bbaa68d54da6cc236caba4e60b57a423c2b772))
* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#43](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues/43)) ([64c1f74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/64c1f7400331560e418687a6db1d48330379bf58))

## [1.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/compare/v1.0.0...v1.0.1) (2026-04-30)


### Bug Fixes

* pack generator DLL under analyzers/dotnet/cs ([baabb5a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/baabb5a8ae2a458e88000622404638d868c7de7d))
* pack generator DLL under analyzers/dotnet/cs ([f2dde99](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/f2dde993175b724dafd7969c25e3dc627d9a6973))

## 1.0.0 (2026-04-01)


### Features

* add notify attribute definitions ([58220bd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/58220bd51d0614347b6aa62db4b526cf8acce046))
* add NotifyGenerator with all four async notify interfaces ([11d4c5e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/11d4c5e8c559beb27384ad40482766ca8013578c))
* add OldValue and NewValue to AsyncPropertyChangedEventArgs ([dd6796a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/dd6796a47ecb76e036ca6c91b6094908ad25b4bd))
* add OldValue and NewValue to AsyncPropertyChangingEventArgs ([6428def](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/6428def25b58d3d80e413f0c59cfbb1e29f0e7a8))
* pass OldValue and NewValue through generator to property event args ([97e63f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/97e63f217fdcbf3ee26ece91969c73badb184cd5))


### Bug Fixes

* add frontmatter with slug: / to getting-started for root URL ([2244813](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/22448135578f924357b6e6214da3833b044bc81c))
* replace out-of-docs relative link in performance.md with inline code ([3bb1531](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/3bb15310828a121c533398ccdf6f280b649d003c))
* respect field-level InvokeSequentially in SetXxxAsync; add snapshot test ([6475907](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/64759073c1d2c01cb3a82551ccdb55e7ff84c3ec))


### Performance Improvements

* add CommunityToolkitViewModel for benchmark comparison ([14338a6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/14338a69fe6df0da85e2778feeacc440e52548a3))
* add FodyViewModel for benchmark comparison ([c4a5b7d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/c4a5b7d3f4fa50f2dc51e0d9fa287e2d1c4c2d52))
* add INPC framework comparison benchmarks ([e5b8642](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/e5b86425418c6f7818c664acbc8742050fc8c05d))
* extend benchmark with CommunityToolkit.Mvvm and PropertyChanged.Fody comparisons ([6a8351d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/6a8351d863025b6e155117f3d4c7bbeac9c287ca))
* update benchmark tables with real 4-way comparison results ([3fc3814](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/commit/3fc381490c2d790588c268116f0b8c8de5b0ecb3))
