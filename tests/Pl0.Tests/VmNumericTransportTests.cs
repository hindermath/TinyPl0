using Pl0.Core;
using Pl0.Vm;

namespace Pl0.Tests;

public sealed class VmNumericTransportTests
{
    private static readonly Instruction[] Program =
    [
        new(Opcode.Int, 0, 3), new(Opcode.Cal, 0, 3), new(Opcode.Opr, 0, 0),
        new(Opcode.Int, 0, 3), new(Opcode.Cal, 0, 6), new(Opcode.Opr, 0, 0),
        new(Opcode.Int, 0, 4), new(Opcode.Opr, 0, 14), new(Opcode.Sto, 0, 3),
        new(Opcode.Lod, 0, 3), new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 0)
    ];

    [Fact]
    public void TransportThroughCAndRestoreBothCallers()
    {
        var batch = new VirtualMachine();
        var vm = new SteppableVirtualMachine();
        var first = new Adapter();
        var second = new Adapter();
        var run = batch.Run(Program, first);
        vm.Initialize(Program, second);
        var returns = new Stack<(int P, int B, int T)>();
        while (vm.IsRunning)
        {
            VmState before = vm.State;
            if (before.CurrentInstruction?.Op == Opcode.Cal)
                returns.Push((before.P + 1, before.B, before.T));
            VmState after = vm.Step().State;
            if (before.P is 5 or 11)
            {
                Assert.Equal(before.P == 11 ? (5, 4, 6) : (2, 1, 3), returns.Pop());
                Assert.Equal(before.P == 11 ? (5, 4, 6) : (2, 1, 3), (after.P, after.B, after.T));
            }
        }
        Assert.Equal(VmCompletionReason.Halted, run.Reason);
        Assert.Equal(run.Reason, vm.Step().Reason);
        Assert.Equal(12, run.ExecutedInstructions);
        Assert.Empty(returns);
        foreach (var adapter in new[] { first, second })
        {
            Assert.Equal(1, adapter.Reads);
            Assert.Equal([3.75], adapter.Output);
        }

        var normal = new BufferedPl0Io([13, 17]);
        Assert.True(batch.Run(Program, normal).Success);
        vm.Initialize(Program, normal);
        while (vm.IsRunning) vm.Step();
        Assert.Equal(VmCompletionReason.Halted, vm.Step().Reason);
        Assert.Equal([13, 17], normal.Output);
    }

    [Fact]
    public void RejectTypedOperandsAndProtectedStores()
    {
        foreach (Instruction access in new Instruction[]
        {
            new(Opcode.Opr, 0, 1), new(Opcode.Opr, 0, 6), new(Opcode.Jpc, 0, 0),
            new(Opcode.Sto, 1, 2), new(Opcode.Sto, 2, 6)
        })
            Fault([.. Program[..8], access], new(EnableStoreTrace: true), () => new(), 99, 8, 7);
        foreach (int op in new[] { 2, 3, 4, 5, 8, 9, 10, 11, 12, 13 })
        {
            Fault([.. Program[..8], new(Opcode.Lit, 0, 2), new(Opcode.Opr, 0, op)], new(), () => new(), 99, 9, 8);
            Fault([.. Program[..7], new(Opcode.Lit, 0, 2), Program[7], new(Opcode.Opr, 0, op)], new(), () => new(), 99, 9, 8);
        }
    }

    [Fact]
    public void InputAndHostErrorsPreserveConfirmedState()
    {
        Fault(Program, new(), () => new(new FormatException("private")), 97, 7, 6);
        Fault(Program, new(), () => new(new EndOfStreamException("private")), 98, 7, 6);
        Fault(Program, new(), () => new(new IOException("private")), 211, 7, 6);
        Fault(Program, new(), () => new(value: 4.5), 97, 7, 6);
        Fault(Program, new(), () => new(writeFailure: true), 211, 10, 9);
        Fault(Program, new(EnableStoreTrace: true), () => new(writeFailure: true), 211, 8, 7);
    }

    [Fact]
    public void CancelBeforeFetch()
    {
        Fault(Program, new(), () => new(), 210, 0, 0, new CancellationToken(true));
        var io = new Adapter();
        var vm = new SteppableVirtualMachine();
        vm.Initialize(Program, io);
        for (int i = 0; i < 8; i++) vm.Step();
        var result = vm.Step(new CancellationToken(true));
        Assert.Equal(210, Assert.Single(result.Diagnostics).Code);
        Assert.Equal((10, 8), (result.State.P, result.ExecutedInstructions));
        Assert.Empty(io.Output);
        Assert.Same(result, vm.Step());
    }

    private static void Fault(Instruction[] program, VirtualMachineOptions options, Func<Adapter> factory,
        int code, int position, int count, CancellationToken token = default)
    {
        var first = factory();
        var second = factory();
        var run = new VirtualMachine().Run(program, first, options, token);
        var vm = new SteppableVirtualMachine();
        vm.Initialize(program, second, options, token);
        for (int i = 1; i < count; i++) Assert.Equal(VmStepStatus.Running, vm.Step().Status);
        var before = vm.State;
        var step = vm.Step();
        Assert.Equal(code, Assert.Single(run.Diagnostics).Code);
        Assert.DoesNotContain("private", run.Diagnostics[0].Message);
        Assert.Equal(run.Diagnostics, step.Diagnostics);
        Assert.Equal(run.Reason, step.Reason);
        Assert.Equal(code switch
        {
            97 => VmCompletionReason.InputFormatError, 98 => VmCompletionReason.InputEndOfStream,
            99 => VmCompletionReason.StackFault, 210 => VmCompletionReason.Cancelled, _ => VmCompletionReason.IoFault
        }, run.Reason);
        foreach (var state in new[] { run.State, step.State })
        {
            Assert.Equal((position, count, before.B, before.T), (state.P, state.ExecutedInstructions, state.B, state.T));
            Assert.Equal(before.Stack, state.Stack);
            Assert.Equal(before.Slots, state.Slots);
        }
        Assert.Equal(code == 210 ? 0 : 1, first.Reads);
        Assert.Equal(first.Reads, second.Reads);
        Assert.Empty(first.Output);
        Assert.Empty(second.Output);
        Assert.Same(step, vm.Step());
    }

    [Fact]
    public void SnapshotBeforeOutputSurvivesEditsStepAndRestart()
    {
        var vm = new SteppableVirtualMachine();
        var reference = new SteppableVirtualMachine();
        var io = new Adapter();
        vm.Initialize(Program, io);
        reference.Initialize(Program, new Adapter());
        VmStepResult saved = null!;
        for (int i = 0; i < 8; i++)
        {
            saved = vm.Step();
            reference.Step();
        }
        var original = reference.State;
        Assert.Equal((10, 7, 11, 8), (original.P, original.B, original.T, original.ExecutedInstructions));
        Assert.Equal(Program[10], original.CurrentInstruction);
        Assert.All(original.Slots[1..10], slot => Assert.True(slot.IsControl && slot.Transport is null));
        Assert.Equal(new VmSlot(0, Transport: 3.75), original.Slots[10]);
        Assert.Equal(original.Slots[10], original.Slots[11]);
        Array.Clear(saved.State.Slots);
        Array.Fill(saved.State.Stack, -1);
        var (_, _, _, copy, _) = saved.State;
        Array.Clear(copy);
        Compare(reference.Step().State, vm.Step().State);
        Assert.Equal([3.75], io.Output);
        while (vm.IsRunning) vm.Step();
        Assert.DoesNotContain(vm.State.Slots, slot => slot.IsControl);
        vm.Initialize(Program, new BufferedPl0Io());
        Compare(original, saved.State);

        var run = new VirtualMachine().Run(Program, new Adapter(), new(InstructionBudget: 8));
        Assert.Equal(VmCompletionReason.InstructionBudgetExceeded, run.Reason);
        Assert.Equal(12, run.StackSnapshot.Length);
        Assert.Equal(501, run.State.Stack.Length);
        Array.Clear(run.State.Slots);
        Array.Clear(run.StackSnapshot);
        Array.Clear(run.State.Stack);
        Assert.Equal(original.Stack[..12], run.StackSnapshot);
        Compare(original, run.State);

        static void Compare(VmState expected, VmState actual)
        {
            Assert.Equal((expected.P, expected.B, expected.T, expected.CurrentInstruction, expected.ExecutedInstructions),
                (actual.P, actual.B, actual.T, actual.CurrentInstruction, actual.ExecutedInstructions));
            Assert.Equal(expected.Slots, actual.Slots);
            Assert.Equal(expected.Stack, actual.Stack);
        }
    }

    [Fact]
    public void BatchLoadsDoNotCopyTheStackPerInstruction()
    {
        Instruction[] loop = [new(Opcode.Int, 0, 4), new(Opcode.Lod, 0, 3),
            new(Opcode.Sto, 0, 3), new(Opcode.Jmp, 0, 1)];
        long before = GC.GetAllocatedBytesForCurrentThread();
        var run = new VirtualMachine().Run(loop, options: new(StackSize: 10_000, InstructionBudget: 301));
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(VmCompletionReason.InstructionBudgetExceeded, run.Reason);
        Assert.True(allocated < 4_000_000, $"Bytes: {allocated}");
    }

    [Fact]
    public void TypedValuesCannotSupplyReturnAddressesOrLinks()
    {
        Fault([new(Opcode.Lit, 0, 1), Program[7], new(Opcode.Opr, 0, 0)], new(), () => new(), 99, 2, 3);
        Fault([new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 1), Program[7], new(Opcode.Opr, 0, 0)],
            new(), () => new(), 99, 3, 4);
    }

    [Fact]
    public void ReusingTypedSlotsForControlResetsTheType()
    {
        Instruction[] code = [new(Opcode.Int, 0, 3), Program[7], Program[10], new(Opcode.Cal, 0, 5),
            new(Opcode.Opr, 0, 0), new(Opcode.Int, 0, 3), new(Opcode.Opr, 0, 0)];
        var vm = new SteppableVirtualMachine();
        var io = new Adapter();
        vm.Initialize(code, io);
        vm.Step();
        vm.Step();
        Assert.Equal(3.75, vm.Step().State.Slots[4].Transport);
        var call = vm.Step().State;
        Assert.Equal((5, 4, 3), (call.P, call.B, call.T));
        Assert.Equal(new VmSlot(1, IsControl: true), call.Slots[4]);
        Assert.Equal(new VmSlot(1, IsControl: true), call.Slots[5]);
        Assert.Equal(new VmSlot(4, IsControl: true), call.Slots[6]);
        while (vm.IsRunning) vm.Step();
        var run = new VirtualMachine().Run(code, new Adapter());
        Assert.True(run.Success);
        Assert.Equal(run.State.Slots, vm.State.Slots);
        Assert.Equal([3.75], io.Output);
    }

    private sealed class Adapter(Exception? error = null, double value = 3.75, bool writeFailure = false) : IVmTransportIo
    {
        internal int Reads { get; private set; }
        internal List<double> Output { get; } = [];
        public int ReadInt() => throw new InvalidOperationException("private integer input");
        public void WriteInt(int value) => throw new InvalidOperationException("private integer output");
        public double ReadDouble()
        {
            Reads++;
            if (error is not null) throw error;
            return value;
        }
        public void WriteDouble(double number)
        {
            if (writeFailure) throw new IOException("private");
            Output.Add(number);
        }
    }
}
