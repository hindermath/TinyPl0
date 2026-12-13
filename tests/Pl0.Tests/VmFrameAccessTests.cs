using Pl0.Core;
using Pl0.Vm;

namespace Pl0.Tests;

public sealed class VmFrameAccessTests
{
    [Fact]
    public void FirstProtectedStore()
    {
        Reject([new(Opcode.Int, 0, 3), new(Opcode.Lit, 0, 7), new(Opcode.Sto, 0, 2)], 2, 3);
    }

    [Fact]
    public void ProtectEveryLiveHeaderAndAlias()
    {
        foreach (var op in new[] { Opcode.Sto, Opcode.Lod })
        {
            for (int level = 0; level <= 2; level++)
            for (int offset = 0; offset < 3; offset++)
                Nested(new(op, level, offset));
            Nested(new(op, 2, 3));
            Nested(new(op, 2, 6));
            Nested(new(op, 0, int.MaxValue));
        }

        static void Nested(Instruction access) => Reject(
            [new(Opcode.Int, 0, 3), new(Opcode.Cal, 0, 3), new(Opcode.Opr, 0, 0),
             new(Opcode.Int, 0, 3), new(Opcode.Cal, 0, 6), new(Opcode.Opr, 0, 0),
             new(Opcode.Int, 0, 4), new(Opcode.Lit, 0, 7), access], 8, 7);
    }

    [Fact]
    public void CallProtectsBeforeAllocationEvenAtBaseOne()
    {
        Reject([new(Opcode.Cal, 0, 2), new(Opcode.Opr, 0, 0), new(Opcode.Lit, 0, 7)], 2, 2);
        foreach (Instruction access in new Instruction[]
        {
            new(Opcode.Lit, 0, 7), new(Opcode.Lod, 1, 3), new(Opcode.Opr, 0, 14), new(Opcode.Cal, 0, 1)
        })
        {
            for (int partial = 0; partial <= 2; partial++)
                Reject([new(Opcode.Int, 0, 4), new(Opcode.Cal, 0, 2), new(Opcode.Int, 0, partial), access], 3, 4);
        }
    }

    [Fact]
    public void NoHeaderOrCallerOperands()
    {
        foreach (Instruction access in new Instruction[]
        {
            new(Opcode.Opr, 0, 1), new(Opcode.Opr, 0, 6), new(Opcode.Opr, 0, 15),
            new(Opcode.Sto, 0, 3), new(Opcode.Jpc, 0, 0), new(Opcode.Opr, 0, 2)
        })
        {
            Reject([new(Opcode.Int, 0, 3), access], 1, 2);
            Reject([new(Opcode.Int, 0, 5), new(Opcode.Cal, 0, 2), access], 2, 3);
        }
        foreach (int code in new[] { 2, 3, 4, 5, 8, 9, 10, 11, 12, 13 })
            Reject([new(Opcode.Int, 0, 3), new(Opcode.Lit, 0, 1), new(Opcode.Opr, 0, code)], 2, 3);
    }

    [Fact]
    public void RejectMissingStaticParentAndFailedReturn()
    {
        Reject([new(Opcode.Int, 0, 4), new(Opcode.Lod, 1, 4)], 1, 2);
        Reject([new(Opcode.Lit, 0, 1), new(Opcode.Cal, 1, 0)], 1, 2);
        // Die Fortsetzung hinter dem letzten Cal liegt außerhalb des Programms.
        // The continuation after the final Cal is outside the program.
        Reject([new(Opcode.Jmp, 0, 2), new(Opcode.Opr, 0, 0), new(Opcode.Cal, 0, 1)], 1, 3);
    }

    [Fact]
    public void ReturningReleasesOnlyTheTopFrame()
    {
        Instruction[] prefix = [new(Opcode.Int, 0, 3), new(Opcode.Cal, 0, 4),
            new(Opcode.Lit, 0, 8), new(Opcode.Jmp, 0, 6), new(Opcode.Int, 0, 3), new(Opcode.Opr, 0, 0)];
        Reject([.. prefix, new(Opcode.Sto, 0, 1)], 6, 7);
        Instruction[] reuse = [.. prefix, new(Opcode.Lit, 0, 9), new(Opcode.Lit, 0, 10),
            new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 0)];
        var io = new BufferedPl0Io();
        Assert.True(new VirtualMachine().Run(reuse, io).Success);
        var vm = new SteppableVirtualMachine();
        vm.Initialize(reuse, io);
        while (vm.IsRunning) vm.Step();
        Assert.Equal(VmCompletionReason.Halted, vm.Step().Reason);
        Assert.Equal([10, 9, 8, 10, 9, 8], io.Output);
    }

    [Fact]
    public void ValidateTheExactProgramThatWillRun()
    {
        var io = new Probe();
        var result = new VirtualMachine().Run(new ChangingSource(), io);
        Assert.Equal(VmCompletionReason.Halted, result.Reason);
        Assert.Equal(0, io.Reads);
    }

    // Ein Host kann beim zweiten Lesen andere Befehle liefern.
    // A host can supply different instructions on a second read.
    private sealed class ChangingSource : IReadOnlyList<Instruction>
    {
        public int Count => 1;
        public Instruction this[int index] => new(Opcode.Opr, 0, 0);
        public IEnumerator<Instruction> GetEnumerator() { yield return new(Opcode.Opr, 0, 14); }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    [Fact]
    public void DistinguishSplitAllocationFromOrdinaryValues()
    {
        Reject([new(Opcode.Int, 0, 1), new(Opcode.Int, 0, 2), new(Opcode.Lit, 0, 7),
            new(Opcode.Sto, 0, 0)], 3, 4);
        Instruction[] code = [new(Opcode.Lit, 0, 7), new(Opcode.Int, 0, 2), new(Opcode.Lod, 0, 0),
            new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 0)];
        var io = new BufferedPl0Io();
        Assert.True(new VirtualMachine().Run(code, io).Success);
        Assert.Equal([7], io.Output);
    }

    [Fact]
    public void CheckReturnAndAddressBoundariesBeforeEffects()
    {
        Reject([new(Opcode.Int, 0, 3), new(Opcode.Lit, 0, 5), new(Opcode.Sto, 1, 4)], 2, 3);
        Reject([new(Opcode.Int, 0, 499), new(Opcode.Cal, 0, 0)], 1, 2);
        Reject([new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, -1), new(Opcode.Lit, 0, 1),
            new(Opcode.Opr, 0, 0)], 3, 4);
        Reject([new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 1),
            new(Opcode.Opr, 0, 0)], 3, 4);
    }

    [Fact]
    public void ProtectedPushHasItsOwnLocalizedMessage()
    {
        foreach (var (language, text) in new[] { ("de", "Steuerplatz"), ("en", "control slot") })
        {
            var result = new VirtualMachine().Run([new(Opcode.Cal, 0, 1), new(Opcode.Lit, 0, 8)],
                options: new(Language: language));
            Assert.Contains(text, Assert.Single(result.Diagnostics).Message);
        }
    }

    [Fact]
    public void ResolveNonLocalDataAcrossNestedCalls()
    {
        Instruction[] code = [new(Opcode.Int, 0, 4), new(Opcode.Cal, 0, 5), new(Opcode.Lod, 0, 3),
            new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 0), new(Opcode.Int, 0, 3),
            new(Opcode.Cal, 1, 8), new(Opcode.Opr, 0, 0), new(Opcode.Int, 0, 3),
            new(Opcode.Lit, 0, 42), new(Opcode.Sto, 1, 3), new(Opcode.Opr, 0, 0)];
        var io = new BufferedPl0Io();
        var run = new VirtualMachine().Run(code, io);
        var vm = new SteppableVirtualMachine();
        vm.Initialize(code, io);
        while (vm.IsRunning) vm.Step();
        Assert.True(run.Success);
        Assert.Equal(run.State.Slots, vm.State.Slots);
        Assert.Equal([42, 42], io.Output);
    }

    [Fact]
    public void InvalidUnframedContinuationLeavesRegistersIntact()
    {
        foreach (int address in new[] { -1, int.MaxValue })
        {
            Instruction[] code = [new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 1),
                new(Opcode.Lit, 0, address), new(Opcode.Opr, 0, 0)];
            var run = new VirtualMachine().Run(code);
            var vm = new SteppableVirtualMachine();
            vm.Initialize(code);
            vm.Step();
            vm.Step();
            var before = vm.Step().State;
            var step = vm.Step();
            Assert.Equal(VmCompletionReason.RuntimeFault, run.Reason);
            Assert.Equal(run.Reason, step.Reason);
            Assert.Equal(99, Assert.Single(run.Diagnostics).Code);
            Assert.Equal(run.Diagnostics, step.Diagnostics);
            foreach (var state in new[] { run.State, step.State })
            {
                Assert.Equal((3, 1, 3, 4), (state.P, state.B, state.T, state.ExecutedInstructions));
                Assert.Equal(before.Slots, state.Slots);
            }
        }
    }

    private static void Reject(Instruction[] program, int position, int count)
    {
        var options = new VirtualMachineOptions(EnableStoreTrace: true, InstructionBudget: 30);
        var batchIo = new Probe();
        var run = new VirtualMachine().Run(program, batchIo, options);
        var stepIo = new Probe();
        var vm = new SteppableVirtualMachine();
        vm.Initialize(program, stepIo, options);
        for (int i = 1; i < count; i++)
            Assert.Equal(VmStepStatus.Running, vm.Step().Status);
        VmState before = vm.State;
        var step = vm.Step();
        Assert.Equal((VmCompletionReason.StackFault, VmCompletionReason.StackFault), (run.Reason, step.Reason));
        Assert.Equal(99, Assert.Single(run.Diagnostics).Code);
        Assert.Equal(run.Diagnostics, step.Diagnostics);
        Assert.Equal(count, run.ExecutedInstructions);
        Assert.Equal(count, step.ExecutedInstructions);
        foreach (var state in new[] { run.State, step.State })
        {
            Assert.Equal((position, before.B, before.T, count), (state.P, state.B, state.T, state.ExecutedInstructions));
            Assert.Equal(program[position], state.CurrentInstruction);
            Assert.Equal(before.Stack, state.Stack);
            Assert.Equal(before.Slots, state.Slots);
        }
        Assert.Equal((0, 0), (batchIo.Reads, stepIo.Reads));
        Assert.Empty(batchIo.Output);
        Assert.Empty(stepIo.Output);
        Assert.Same(step, vm.Step());
    }

    private sealed class Probe : IPl0Io
    {
        internal int Reads { get; private set; }
        internal List<int> Output { get; } = [];
        public int ReadInt() => ++Reads;
        public void WriteInt(int value) => Output.Add(value);
    }
}
