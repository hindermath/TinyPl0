using System.Security.Cryptography;
using System.Text.Json;
using Pl0.Core;
using Pl0.Vm;

namespace Pl0.Tests;

public sealed class VmCompatibilityTests
{
    [Fact]
    public void CatalogMatchesIndependentCaller()
    {
        var cases = CatalogCasesTests.LoadCases();
        Assert.Equal(41, cases.Count);
        Assert.Equal(21, cases.Count(c => c.Run && c.CompileSuccess));
        foreach (bool step in new[] { false, true })
        {
            // Der Hash bindet auch ungenutzte Plätze und die Reihenfolge aller Diagnosen.
            // The digest also covers unused slots and the order of every diagnostic.
            var rows = new List<object>();
            foreach (var item in cases)
            {
                string path = CatalogCasesTests.ResolveCasePath(item.Name, item.Folder);
                var compilation = new Pl0Compiler().Compile(File.ReadAllText(path),
                    CatalogCasesTests.CreateCompilerOptions(item));
                Assert.Equal(item.CompileSuccess, compilation.Success);
                var io = CatalogCasesTests.CreateIo(item);
                var options = new VirtualMachineOptions(EnableStoreTrace: item.StoreTrace);
                VmState? state = null;
                VmCompletionReason? reason = null;
                IReadOnlyList<VmDiagnostic>? errors = null;
                if (compilation.Success)
                {
                    if (step)
                    {
                        var vm = new SteppableVirtualMachine();
                        vm.Initialize(compilation.Instructions, io, options);
                        VmStepResult last;
                        do { last = vm.Step(); } while (vm.IsRunning);
                        (state, _, errors) = last;
                        reason = last.Reason;
                    }
                    else
                    {
                        var result = new VirtualMachine().Run(compilation.Instructions, io, options);
                        state = result.State;
                        errors = result.Diagnostics;
                        reason = result.Reason;
                        Assert.Equal(state.Stack[..(state.T + 1)], result.StackSnapshot);
                    }
                }
                rows.Add(new
                {
                    item.Name, success = compilation.Success, compile = compilation.Diagnostics.Select(d => d.Code),
                    code = state is null ? null : PCodeSerializer.ToAsm(compilation.Instructions).ReplaceLineEndings("\n").TrimEnd(),
                    output = io.Output, diagnostics = errors?.Select(d => d.Code), reason = reason?.ToString(),
                    count = state?.ExecutedInstructions, p = state?.P, b = state?.B, t = state?.T, stack = state?.Stack
                });
            }
            Assert.Equal("cf52e3f3797caa33c0ec7ee6ec4fe5d5aa87fc08f35a47b828517425b238bccd",
                Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows))));
        }
    }

    [Fact]
    public void UnframedLowSlotsRemainData()
    {
        foreach (Instruction[] code in new Instruction[][]
        {
            [new(Opcode.Lit, 0, 7), new(Opcode.Lit, 0, 2), new(Opcode.Opr, 0, 2),
             new(Opcode.Opr, 0, 15), new(Opcode.Opr, 0, 0)],
            [new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 2), new(Opcode.Lit, 0, 9),
             new(Opcode.Sto, 0, 0), new(Opcode.Lit, 0, 0), new(Opcode.Sto, 0, 2),
             new(Opcode.Lod, 0, 0), new(Opcode.Opr, 0, 15), new(Opcode.Lit, 0, 0),
             new(Opcode.Sto, 0, 2), new(Opcode.Opr, 0, 0)]
        })
        {
            var io = new BufferedPl0Io();
            Assert.Equal(VmCompletionReason.Halted, new VirtualMachine().Run(code, io).Reason);
            Assert.Equal([9], io.Output);
            var vm = new SteppableVirtualMachine();
            vm.Initialize(code, io);
            while (vm.IsRunning) vm.Step();
            Assert.Equal(VmCompletionReason.Halted, vm.Step().Reason);
            Assert.Equal([9, 9], io.Output);
        }
    }
}
