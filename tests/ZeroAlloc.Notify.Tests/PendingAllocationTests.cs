using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Notify.Tests;

/// <summary>
/// What a generated setter allocates when a handler has not completed, and on the paths that never
/// reach a handler. The handlers return a task that stays pending until the test completes it, so
/// the call cannot finish synchronously. Allocations are counted on the current thread only.
/// </summary>
public class PendingAllocationTests
{
    private const int Iterations = 1_000;

    // The synchronous gate on purpose: the returned tasks stay pending until the test completes
    // them, so what is measured is the setter call itself, which runs on this thread.

    private sealed class PendingHandler
    {
        private readonly TaskCompletionSource _gate = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public ValueTask Handle(AsyncPropertyChangedEventArgs args, CancellationToken ct) => new(_gate.Task);

        public ValueTask HandleChanging(AsyncPropertyChangingEventArgs args, CancellationToken ct) => new(_gate.Task);

        public void Complete() => _gate.SetResult();
    }

    // The gate makes as many calls as it needs to see a stable figure, so the number of calls is
    // not known up front. The tasks go into a ring of fixed size: an overwritten task shares its
    // handler's gate and completes with the others.
    private const int Ring = 4_096;

    // A pending changed handler: the setter has to hand back something that completes later.
    [Fact]
    public async Task SetIntProperty_OneChangedHandlerPending()
    {
        var vm = new AllocationViewModel();
        var handler = new PendingHandler();
        vm.PropertyChangedAsync += handler.Handle;
        var tasks = new ValueTask[Ring];
        var next = 0;

        AllocationGate.AssertBudget(PendingOneChanged, Iterations,
            () => tasks[next++ % Ring] = vm.SetCountAsync(next), "SetCountAsync, one pending PropertyChanged handler");

        Assert.All(tasks.Take(Math.Min(next, Ring)), t => Assert.False(t.IsCompleted));
        handler.Complete();
        foreach (var t in tasks)
            await t;
    }

    [Fact]
    public async Task SetIntProperty_FiveChangedHandlersPending()
    {
        var vm = new AllocationViewModel();
        var handler = new PendingHandler();
        for (var h = 0; h < 5; h++)
            vm.PropertyChangedAsync += handler.Handle;
        var tasks = new ValueTask[Ring];
        var next = 0;

        AllocationGate.AssertBudget(PendingFiveChanged, Iterations,
            () => tasks[next++ % Ring] = vm.SetCountAsync(next), "SetCountAsync, five pending PropertyChanged handlers");

        Assert.All(tasks.Take(Math.Min(next, Ring)), t => Assert.False(t.IsCompleted));
        handler.Complete();
        foreach (var t in tasks)
            await t;
    }

    [Fact]
    public async Task SetSequentialIntProperty_OneChangedHandlerPending()
    {
        var vm = new AllocationViewModel();
        var handler = new PendingHandler();
        vm.PropertyChangedAsync += handler.Handle;
        var tasks = new ValueTask[Ring];
        var next = 0;

        AllocationGate.AssertBudget(PendingSequentialOneChanged, Iterations,
            () => tasks[next++ % Ring] = vm.SetSequentialCountAsync(next), "SetSequentialCountAsync, one pending PropertyChanged handler");

        Assert.All(tasks.Take(Math.Min(next, Ring)), t => Assert.False(t.IsCompleted));
        handler.Complete();
        foreach (var t in tasks)
            await t;
    }

    // A pending changing handler holds the assignment back, so the rest of the setter has to wait.
    [Fact]
    public async Task SetIntProperty_OneChangingHandlerPending()
    {
        var vm = new AllocationViewModel();
        var handler = new PendingHandler();
        vm.PropertyChangingAsync += handler.HandleChanging;
        var tasks = new ValueTask[Ring];
        var next = 0;

        AllocationGate.AssertBudget(PendingOneChanging, Iterations,
            () => tasks[next++ % Ring] = vm.SetCountAsync(next), "SetCountAsync, one pending PropertyChanging handler");

        Assert.All(tasks.Take(Math.Min(next, Ring)), t => Assert.False(t.IsCompleted));
        handler.Complete();
        foreach (var t in tasks)
            await t;
    }

    [Fact]
    public void SetIntProperty_SameValue_WithSubscribers_DoesNotAllocate()
    {
        var vm = new AllocationViewModel();
        vm.PropertyChangingAsync += (_, _) => ValueTask.CompletedTask;
        vm.PropertyChangedAsync += (_, _) => ValueTask.CompletedTask;
        AllocationGate.AssertBudget(0, Iterations, () =>
        {
            var task = vm.SetCountAsync(0);
            Assert.True(task.IsCompletedSuccessfully);
        }, "SetCountAsync, unchanged value, with subscribers");
    }

    [Fact]
    public void SetStringProperty_SameValue_NoSubscribers_DoesNotAllocate()
    {
        var vm = new AllocationViewModel();
        AllocationGate.AssertBudget(0, Iterations, () =>
        {
            var task = vm.SetNameAsync("");
            Assert.True(task.IsCompletedSuccessfully);
        }, "SetNameAsync, unchanged value, no subscribers");
    }

    // Figures per call on 64-bit, measured on net10.0 Release. What remains is what AsyncEvents
    // allocates for a handler that has not completed, 336 B for one handler and 408 B for five. The
    // setter itself returns that task as it is and adds nothing. Before the setter was a plain
    // method, an async state machine box of 128 B came on top: 464, 536 and 312 B for the
    // sequential case, which here is 184 B.
    private const int PendingOneChanged = 336;
    private const int PendingFiveChanged = 408;
    private const int PendingSequentialOneChanged = 184;

    // A pending PropertyChanging handler holds the assignment back, so the setter continues in an
    // async method after it: 336 B from AsyncEvents plus that method's 144 B state machine box,
    // which holds the pending task. It was 464 B, so this path costs 16 B more than before.
    private const int PendingOneChanging = 480;
}
