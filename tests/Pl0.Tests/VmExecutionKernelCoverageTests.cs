using System.Globalization;
using System.Resources;
using Pl0.Core;
using Pl0.Vm;

namespace Pl0.Tests;

public sealed class VmExecutionKernelCoverageTests
{
    [Theory]
    [InlineData("de", "Stack-Überlauf")]
    [InlineData("en", "Stack overflow")]
    public void Missing_Resources_Use_Language_Specific_Safe_Fallbacks(string language, string expected)
    {
        var options = new VirtualMachineOptions(
            StackSize: 3,
            Language: language,
            Messages: new MissingResourceManager());

        VmExecutionResult result = new VirtualMachine().Run(
            [new(Opcode.Lit, 0, 1), new(Opcode.Lit, 0, 2), new(Opcode.Lit, 0, 3), new(Opcode.Lit, 0, 4)],
            options: options);

        Assert.Equal(VmCompletionReason.StackFault, result.Reason);
        Assert.Contains(expected, Assert.Single(result.Diagnostics).Message);
    }

    [Theory]
    [InlineData("de", "Ungültiges")]
    [InlineData("en", "Invalid")]
    public void Missing_Resources_Also_Cover_Preflight_Fallbacks(string language, string expected)
    {
        var options = new VirtualMachineOptions(
            Language: language,
            Messages: new MissingResourceManager(),
            MaximumProgramLength: 1);

        VmExecutionResult result = new VirtualMachine().Run(
            [new(Opcode.Lit, 0, 1), new(Opcode.Opr, 0, 0)],
            options: options);

        Assert.Equal(VmCompletionReason.InvalidProgram, result.Reason);
        Assert.Contains(expected, Assert.Single(result.Diagnostics).Message);
    }

    [Theory]
    [InlineData("de", "Ganzzahlige Division ist übergelaufen")]
    [InlineData("en", "Integer division overflow")]
    public void Missing_Resources_Use_Safe_Integer_Division_Overflow_Fallbacks(
        string language,
        string expected)
    {
        var options = new VirtualMachineOptions(
            Language: language,
            Messages: new MissingResourceManager());

        VmExecutionResult result = new VirtualMachine().Run(
        [
            new(Opcode.Lit, 0, int.MinValue),
            new(Opcode.Lit, 0, -1),
            new(Opcode.Opr, 0, 5)
        ], options: options);

        Assert.Equal(VmCompletionReason.ArithmeticFault, result.Reason);
        Assert.Contains(expected, Assert.Single(result.Diagnostics).Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("de", "Ungültiger Aufrufrahmen")]
    [InlineData("en", "Invalid call frame")]
    public void Missing_Resources_Use_Safe_Invalid_Return_Frame_Fallbacks(
        string language,
        string expected)
    {
        var options = new VirtualMachineOptions(
            Language: language,
            Messages: new MissingResourceManager());

        VmExecutionResult result = new VirtualMachine().Run(
        [
            new(Opcode.Jmp, 0, 2),
            new(Opcode.Opr, 0, 0),
            new(Opcode.Cal, 0, 1)
        ], options: options);

        Assert.Equal(VmCompletionReason.StackFault, result.Reason);
        Assert.Contains(expected, Assert.Single(result.Diagnostics).Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    public void Binary_Operations_With_One_Operand_Report_Stack_Underflow(int operation)
    {
        VmExecutionResult result = new VirtualMachine().Run(
            [new(Opcode.Lit, 0, 1), new(Opcode.Opr, 0, operation)]);

        Assert.Equal(VmCompletionReason.StackFault, result.Reason);
        Assert.Equal(2, result.ExecutedInstructions);
    }

    [Theory]
    [MemberData(nameof(FatalHostExceptions))]
    public void Fatal_Host_Exceptions_Are_Not_Misreported_As_Recoverable(Exception exception)
    {
        var io = new FatalIo(exception);

        Exception actual = Assert.Throws(exception.GetType(), () =>
            new VirtualMachine().Run([new(Opcode.Opr, 0, 14)], io));

        Assert.Same(exception, actual);
    }

    public static TheoryData<Exception> FatalHostExceptions => new()
    {
        new OutOfMemoryException("fatal"),
        new StackOverflowException("fatal"),
        new AccessViolationException("fatal")
    };

    [Fact]
    public void Return_Address_Can_Produce_A_Checked_Out_Of_Range_State()
    {
        Instruction[] program =
        [
            new(Opcode.Lit, 0, 1),
            new(Opcode.Lit, 0, 1),
            new(Opcode.Lit, 0, 99),
            new(Opcode.Opr, 0, 0)
        ];

        VmExecutionResult result = new VirtualMachine().Run(program);

        Assert.Equal(VmCompletionReason.RuntimeFault, result.Reason);
        Assert.Equal(4, result.ExecutedInstructions);
    }

    [Fact]
    public void PreflightFallbacksRejectTheWholeProgramBeforeInput()
    {
        foreach (string language in new[] { "de", "en" })
        {
            var options = new VirtualMachineOptions(Language: language, Messages: new MissingResourceManager());
            foreach (Instruction[] code in new Instruction[][]
            {
                [], [new(Opcode.Opr, 0, 14), new((Opcode)99, 0, 0)],
                [new(Opcode.Opr, 0, 14), new(Opcode.Opr, 0, 7)],
                [new(Opcode.Opr, 0, 14), new(Opcode.Cal, 0, -1)]
            })
            {
                var io = new BufferedPl0Io([5]);
                var result = new VirtualMachine().Run(code, io, options);
                Assert.Equal(VmCompletionReason.InvalidProgram, result.Reason);
                Assert.Equal(0, result.ExecutedInstructions);
                Assert.NotEmpty(Assert.Single(result.Diagnostics).Message);
                Assert.Equal(5, io.ReadInt());
            }
        }
    }

    private sealed class MissingResourceManager : ResourceManager
    {
        public override string? GetString(string name, CultureInfo? culture) => null;
    }

    private sealed class FatalIo(Exception exception) : IPl0Io
    {
        public int ReadInt() => throw exception;
        public void WriteInt(int value) => throw exception;
    }
}
