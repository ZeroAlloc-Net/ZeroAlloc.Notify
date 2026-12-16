namespace ZeroAlloc.Notify.Tests;

/// <summary>
/// A class whose own members use the names the generated setter and its helpers use for
/// parameters and locals, and the names the generator picks for its private helper methods.
/// The generated code must still compile and behave the same.
/// </summary>
[NotifyPropertyChangedAsync]
[NotifyPropertyChangingAsync]
public partial class CollidingNamesViewModel
{
    [ObservableProperty] private int __pending;
    [ObservableProperty] private int value;
    [ObservableProperty] private int ct;
    [ObservableProperty] private int __old;
    [ObservableProperty] private int __changing;
    [ObservableProperty] private int __changed;
    [ObservableProperty] private int __oce;
    [ObservableProperty] private int __ex;
    [ObservableProperty] private int __handler;
    [ObservableProperty] private int propertyName;
    [ObservableProperty] private int oldValue;
    [ObservableProperty] private int newValue;
    [ObservableProperty] private string args = "";

    // The names the generator would pick for its helpers, taken by the user's own members.
    public int HelperCalls;

    private static ValueTask __NotifyCanceledAsync(OperationCanceledException exception) => default;

    private ValueTask __SetPendingContinueAsync(ValueTask pending, int old, int value, CancellationToken ct)
    {
        HelperCalls++;
        return default;
    }
}
