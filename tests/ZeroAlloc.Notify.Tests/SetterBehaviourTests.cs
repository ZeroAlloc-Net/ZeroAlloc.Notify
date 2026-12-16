namespace ZeroAlloc.Notify.Tests;

/// <summary>
/// What a generated setter does with handler failures, and in which order it assigns and raises.
/// These hold for every shape of the setter: a failure comes back through the returned task, never
/// as a synchronous throw, and a cancellation ends the task Canceled with the original exception.
/// </summary>
public class SetterBehaviourTests
{
    [Fact]
    public async Task Setter_AssignsBetweenChangingAndChanged_AndEventsSeeTheRightValues()
    {
        var vm = new AllocationViewModel();
        var log = new List<string>();
        vm.PropertyChangingAsync += (args, _) =>
        {
            log.Add($"changing:{vm.Count}:{args.OldValue.As<int>()}->{args.NewValue.As<int>()}");
            return ValueTask.CompletedTask;
        };
        vm.PropertyChangedAsync += (args, _) =>
        {
            log.Add($"changed:{vm.Count}:{args.OldValue.As<int>()}->{args.NewValue.As<int>()}");
            return ValueTask.CompletedTask;
        };

        await vm.SetCountAsync(5);

        Assert.Equal(new[] { "changing:0:0->5", "changed:5:0->5" }, log, StringComparer.Ordinal);
    }

    [Fact]
    public async Task Setter_PendingChangingHandler_DefersAssignmentAndChangedUntilItCompletes()
    {
        var vm = new AllocationViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var log = new List<string>();
        vm.PropertyChangingAsync += (_, _) => new ValueTask(gate.Task);
        vm.PropertyChangedAsync += (_, _) =>
        {
            log.Add($"changed:{vm.Count}");
            return ValueTask.CompletedTask;
        };

        var task = vm.SetCountAsync(7);

        Assert.False(task.IsCompleted);
        Assert.Equal(0, vm.Count);
        Assert.Empty(log);

        gate.SetResult();
        await task;

        Assert.Equal(7, vm.Count);
        Assert.Equal(new[] { "changed:7" }, log, StringComparer.Ordinal);
    }

    [Fact]
    public async Task Setter_PendingChangedHandler_AssignsFirstAndCompletesWithTheHandler()
    {
        var vm = new AllocationViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        vm.PropertyChangedAsync += (_, _) => new ValueTask(gate.Task);

        var task = vm.SetCountAsync(3);

        Assert.False(task.IsCompleted);
        Assert.Equal(3, vm.Count);

        gate.SetResult();
        await task;
    }

    [Fact]
    public async Task Setter_SameValue_RaisesNothing()
    {
        var vm = new AllocationViewModel();
        var raised = 0;
        vm.PropertyChangingAsync += (_, _) => { raised++; return ValueTask.CompletedTask; };
        vm.PropertyChangedAsync += (_, _) => { raised++; return ValueTask.CompletedTask; };

        await vm.SetCountAsync(0);

        Assert.Equal(0, raised);
    }

    [Fact]
    public async Task Setter_ChangingHandlerThrowsSynchronously_FaultsTheTask_AndDoesNotAssign()
    {
        var vm = new AllocationViewModel();
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangingAsync += (_, _) => throw boom;

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(0, vm.SequentialCount);
    }

    [Fact]
    public async Task Setter_ChangedHandlerThrowsSynchronously_FaultsTheTask_AfterAssigning()
    {
        var vm = new AllocationViewModel();
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangedAsync += (_, _) => throw boom;

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(1, vm.SequentialCount);
    }

    [Fact]
    public async Task Setter_ChangedHandlerReturnsFaultedTask_FaultsTheTask()
    {
        var vm = new AllocationViewModel();
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangedAsync += (_, _) => ValueTask.FromException(boom);

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
    }

    [Fact]
    public async Task Setter_ChangingHandlerReturnsFaultedTask_FaultsTheTask_AndDoesNotAssign()
    {
        var vm = new AllocationViewModel();
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangingAsync += (_, _) => ValueTask.FromException(boom);

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(0, vm.SequentialCount);
    }

    [Fact]
    public async Task Setter_PendingChangingHandlerFaultsLater_FaultsTheTask_AndDoesNotAssign()
    {
        var vm = new AllocationViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangingAsync += (_, _) => new ValueTask(gate.Task);

        var task = Call(() => vm.SetSequentialCountAsync(1));
        Assert.False(task.IsCompleted);
        gate.SetException(boom);

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(0, vm.SequentialCount);
    }

    [Fact]
    public async Task Setter_PendingChangedHandlerFaultsLater_FaultsTheTask()
    {
        var vm = new AllocationViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var boom = new InvalidOperationException("boom");
        vm.PropertyChangedAsync += (_, _) => new ValueTask(gate.Task);

        var task = Call(() => vm.SetSequentialCountAsync(1));
        Assert.False(task.IsCompleted);
        gate.SetException(boom);

        Assert.Same(boom, await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false)));
    }

    [Fact]
    public async Task Setter_ChangedHandlerThrowsCancellation_CancelsTheTask_WithTheSameException()
    {
        var vm = new AllocationViewModel();
        var canceled = new OperationCanceledException("canceled");
        vm.PropertyChangedAsync += (_, _) => throw canceled;

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.True(task.AsTask().IsCanceled);
        Assert.Same(canceled, await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await task.ConfigureAwait(false)));
    }

    [Fact]
    public async Task Setter_ChangingHandlerThrowsCancellation_CancelsTheTask_WithTheSameException()
    {
        var vm = new AllocationViewModel();
        var canceled = new OperationCanceledException("canceled");
        vm.PropertyChangingAsync += (_, _) => throw canceled;

        var task = Call(() => vm.SetSequentialCountAsync(1));

        Assert.True(task.AsTask().IsCanceled);
        Assert.Same(canceled, await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await task.ConfigureAwait(false)));
        Assert.Equal(0, vm.SequentialCount);
    }

    [Fact]
    public async Task Setter_PendingChangedHandlerCanceledLater_CancelsTheTask()
    {
        var vm = new AllocationViewModel();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        vm.PropertyChangedAsync += (_, _) => new ValueTask(gate.Task);

        var task = Call(() => vm.SetSequentialCountAsync(1));
        gate.SetCanceled();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await task.ConfigureAwait(false));
        Assert.True(task.AsTask().IsCanceled);
    }

    // A setter reports a failure through its task. A synchronous throw out of the call itself
    // would fail this helper, not the assertion that follows.
    private static ValueTask Call(Func<ValueTask> setter) => setter();
}
