# ZeroAlloc.Notify

[![NuGet](https://img.shields.io/nuget/v/ZeroAlloc.Notify.svg)](https://www.nuget.org/packages/ZeroAlloc.Notify)
[![Build](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/actions/workflows/ci.yml/badge.svg)](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/actions/workflows/ci.yml)
[![codecov](https://codecov.io/gh/ZeroAlloc-Net/ZeroAlloc.Notify/graph/badge.svg)](https://codecov.io/gh/ZeroAlloc-Net/ZeroAlloc.Notify)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/LICENSE)
[![AOT](https://img.shields.io/badge/AOT--Compatible-passing-brightgreen)](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
[![GitHub Sponsors](https://img.shields.io/github/sponsors/MarcelRoozekrans?style=flat&logo=githubsponsors&color=ea4aaa&label=Sponsor)](https://github.com/sponsors/MarcelRoozekrans)

Source-generated, awaitable `INotifyPropertyChanged` for .NET: `await vm.SetNameAsync("Alice")` returns only after every async handler has finished, with no reflection and NativeAOT support.

## Why ZeroAlloc.Notify

- **Setters you can `await`.** Async validation, saving or coordinated state changes complete before the setter returns. CommunityToolkit.Mvvm and PropertyChanged.Fody only offer synchronous notifications.
- **0 B per change, with or without subscribers,** for reference-type properties and value types of up to 16 bytes without references, such as `int`, `decimal` or `Guid`. The property event args are structs, and their old and new values keep such a value type inline instead of boxing it; tests assert 0 B for sequential and parallel dispatch with synchronous handlers. A larger struct, or one that contains references, is boxed once per value.
- **Works under NativeAOT and trimming.** All plumbing is generated at compile time; CI publishes and runs a NativeAOT sample on every build.
- **Compile-time diagnostics.** A class that is not `partial`, a record, or a stray `[ObservableProperty]` is reported by the build, not discovered at runtime.

## Install

```bash
dotnet add package ZeroAlloc.Notify
```

The source generator ships inside the package.

## Quick start

```csharp
using ZeroAlloc.Notify;

var user = new UserViewModel();

user.PropertyChangedAsync += async (args, ct) =>
{
    await Task.Delay(100, ct);  // e.g. save to a server
    Console.WriteLine($"{args.PropertyName}: {args.OldValue} -> {args.NewValue}, saved");
};

await user.SetNameAsync("Alice");  // returns after the handler has saved
await user.SetAgeAsync(30);

[NotifyPropertyChangedAsync]
public partial class UserViewModel
{
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _age;
}
```

The generator writes the `Name` and `Age` properties, the `SetNameAsync` and `SetAgeAsync` setters and the `PropertyChangedAsync` event.

## What you get

- **Async property notifications**, before and after a change: `[NotifyPropertyChangedAsync]` and `[NotifyPropertyChangingAsync]`. [Observable properties](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/observable-properties.md)
- **Async collection notifications** with `[NotifyCollectionChangedAsync]`. [Collection changes](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/collection-changes.md)
- **Async validation** through `INotifyDataErrorInfoAsync`. [Validation](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/validation.md)
- **Parallel handlers by default, sequential on request** with `[InvokeSequentially]`, and a `CancellationToken` on every setter. [Async notifications](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/async-notifications.md)
- **Build-time checks**, ZAN001 to ZAN006. [Diagnostics](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/diagnostics.md)
- **Typed old and new values**: `args.NewValue.As<int>()` reads a value without boxing it. [Observable properties](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/observable-properties.md#reading-old-and-new-values)
- **Targets** `net10.0` and `net11.0`.
- **Built on [ZeroAlloc.AsyncEvents](https://github.com/ZeroAlloc-Net/ZeroAlloc.AsyncEvents)**, the async event primitive behind every handler.

## Performance

One property change with five handlers attached, .NET 10, all four libraries in one BenchmarkDotNet run. Allocations are exact; the ratio is each library's time against a hand-written `INotifyPropertyChanged` in the same run. Absolute timings are not published.

| Library | Ratio | Launch range | Allocated | Async handlers |
|---|---:|---:|---:|:---:|
| Manual `INotifyPropertyChanged` | 1.00 | | 24 B | no |
| PropertyChanged.Fody | 0.89 | 0.88–0.89 | 0 B | no |
| CommunityToolkit.Mvvm | 1.68 | 1.65–1.73 | 0 B | no |
| **ZeroAlloc.Notify** | **1.60** | 1.56–1.64 | **0 B** | **yes** |

Awaitable handlers have a cost: Notify is slower than hand-written code and Fody. For purely synchronous view models, Fody is the faster choice. Measured with version 2.0 on a laptop, an i9-12900HK on Windows 11 with .NET 10.0.16, three launches, not pinned to cores; the test suite also gates the 0 B. Allocation breakdown, design notes and full numbers: [docs/performance.md](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/docs/performance.md).

## Learn more

- Documentation: [notify.zeroalloc.net](https://notify.zeroalloc.net)
- Runnable example: [`samples/ZeroAlloc.Notify.AotSmoke`](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/tree/main/samples/ZeroAlloc.Notify.AotSmoke), published with NativeAOT in CI
- Related packages: [ZeroAlloc.AsyncEvents](https://github.com/ZeroAlloc-Net/ZeroAlloc.AsyncEvents) and the rest of the [ZeroAlloc family](https://github.com/ZeroAlloc-Net)
- Contributing: issues and pull requests are welcome on [GitHub](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/issues)
- License: [MIT](https://github.com/ZeroAlloc-Net/ZeroAlloc.Notify/blob/main/LICENSE)
