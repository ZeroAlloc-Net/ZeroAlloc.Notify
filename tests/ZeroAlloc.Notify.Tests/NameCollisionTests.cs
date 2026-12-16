namespace ZeroAlloc.Notify.Tests;

public class NameCollisionTests
{
    [Fact]
    public async Task EverySetter_AssignsTheBackingField_WhateverTheFieldIsCalled()
    {
        var vm = new CollidingNamesViewModel();

        await vm.SetPendingAsync(1);
        await vm.SetValueAsync(2);
        await vm.SetCtAsync(3);
        await vm.SetOldAsync(4);
        await vm.SetChangingAsync(5);
        await vm.SetChangedAsync(6);
        await vm.SetOceAsync(7);
        await vm.SetExAsync(8);
        await vm.SetHandlerAsync(9);
        await vm.SetPropertyNameAsync(10);
        await vm.SetOldValueAsync(11);
        await vm.SetNewValueAsync(12);
        await vm.SetArgsAsync("x");

        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 },
            new[] { vm.Pending, vm.Value, vm.Ct, vm.Old, vm.Changing, vm.Changed, vm.Oce, vm.Ex, vm.Handler, vm.PropertyName, vm.OldValue, vm.NewValue });
        Assert.Equal("x", vm.Args);
    }

    [Fact]
    public async Task PendingChangingHandler_ContinuesOnTheGeneratedHelper_NotTheUsersMethodOfTheSameName()
    {
        var vm = new CollidingNamesViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var changed = new List<string>();
        vm.PropertyChangingAsync += (_, _) => new ValueTask(gate.Task);
        vm.PropertyChangedAsync += (args, _) =>
        {
            changed.Add($"{args.PropertyName}:{args.OldValue.As<int>()}->{args.NewValue.As<int>()}");
            return ValueTask.CompletedTask;
        };

        var task = vm.SetPendingAsync(5);
        Assert.False(task.IsCompleted);
        Assert.Equal(0, vm.Pending);

        gate.SetResult();
        await task;

        Assert.Equal(5, vm.Pending);
        Assert.Equal(0, vm.HelperCalls);
        Assert.Equal(new[] { "Pending:0->5" }, changed, StringComparer.Ordinal);
    }

    [Fact]
    public async Task CancellingChangingHandler_EndsTheTaskCanceled_WithTheUsersHelperOfTheSameNamePresent()
    {
        var vm = new CollidingNamesViewModel();
        var oce = new OperationCanceledException("stop");
        vm.PropertyChangingAsync += (_, _) => throw oce;

        var task = vm.SetValueAsync(1);

        Assert.True(task.IsCanceled);
        Assert.Same(oce, await Assert.ThrowsAsync<OperationCanceledException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(0, vm.Value);
    }
}
