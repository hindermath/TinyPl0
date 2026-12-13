using Pl0.Core;

namespace Pl0.Tests;

public sealed class PCodeFormatTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private string Target => Path.Combine(folder.FullName, "exercise.asm");

    public void Dispose() => folder.Delete(true);

    internal static PCodeDocument Exercise() => new(PCodeModel.Float64,
        [new(Opcode.Jmp, 0, 1), new(Opcode.Lit, 0, 1), new(Opcode.Sto, 0, 3), new(Opcode.Lit, 0, 1)],
        [new(PCodeModel.Float64, BitConverter.DoubleToInt64Bits(1.5)),
         new(PCodeModel.Float64, BitConverter.DoubleToInt64Bits(3.75))]);

    [Fact]
    public void FirstFormatRoundTrip()
    {
        var input = Exercise();
        var saved = PCodeFile.SaveV1(Target, input, CancellationToken.None);
        Assert.True(saved.Success && File.Exists(Target), "SaveV1 must write the exercise file.");
        Assert.Equal(68, new FileInfo(Target).Length);

        var loaded = PCodeFile.LoadV1(Target, CancellationToken.None);
        Assert.True(loaded.Success);
        var copy = Assert.IsType<PCodeDocument>(loaded.Document);
        Assert.Equal(1, copy.Version);
        Assert.Equal(PCodeModel.Float64, copy.Model);
        Assert.Equal(input.Instructions.ToArray(), copy.Instructions.ToArray());
        Assert.Equal(input.Constants.ToArray(), copy.Constants.ToArray());
        Assert.Equal(0x3ff8000000000000L, copy.Constants[0].Bits);
        foreach (int i in new[] { 1, 3 })
        {
            int index = copy.Instructions[i].Argument;
            Assert.Equal(1, index);
            Assert.Equal(0x400e000000000000L, copy.Constants[index].Bits);
        }
        Assert.Equal(3, copy.Instructions[2].Argument);
        Assert.Equal(1, copy.Instructions[0].Argument);
    }

    [Fact]
    public void MaximumSizeAndLastIndices()
    {
        var instructions = Enumerable.Repeat(new PCodeFileInstruction(Opcode.Lit, 0, 9999), 10_000).ToArray();
        instructions[0] = new(Opcode.Jpc, int.MaxValue, 9999);
        var constants = Enumerable.Repeat(new PCodeConstant(PCodeModel.Int32, int.MinValue), 10_000).ToArray();
        constants[^1] = new(PCodeModel.Int32, int.MaxValue);
        var input = new PCodeDocument(PCodeModel.Int32, instructions, constants);
        instructions[0] = default;
        constants[^1] = default;
        Assert.True(PCodeFile.SaveV1(Target, input, default).Success);
        Assert.Equal(180_014, new FileInfo(Target).Length);
        var copy = Assert.IsType<PCodeDocument>(PCodeFile.LoadV1(Target, default).Document);
        Assert.Equal(new PCodeFileInstruction(Opcode.Jpc, int.MaxValue, 9999), copy.Instructions[0]);
        Assert.Equal(9999, copy.Instructions[^1].Argument);
        Assert.Equal(int.MaxValue, copy.Constants[9999].Bits);
        Assert.Equal(int.MinValue, copy.Constants[0].Bits);
        Assert.Equal(10_000, copy.Constants.Length);
        Assert.Equal(10_000, copy.Instructions.Length);
    }

    [Fact]
    public void RejectOversizedInputsBeforeCopyAndUnsignedCountOverflow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PCodeDocument(PCodeModel.Int32, new PCodeFileInstruction[10_001], []));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PCodeDocument(PCodeModel.Int32, [], new PCodeConstant[10_001]));
        foreach (int offset in new[] { 6, 10 })
        {
            var bytes = Convert.FromHexString("54504C3001010000000000000000");
            bytes.AsSpan(offset, 4).Fill(255);
            File.WriteAllBytes(Target, bytes);
            var rejected = PCodeFile.LoadV1(Target, default);
            Assert.Equal("PC_SIZE", rejected.Code);
            Assert.Equal(offset, rejected.Offset);
            Assert.Null(rejected.Document);
        }
    }

    [Fact]
    public void WireBytesPreserveSignAndRejectBadExtension()
    {
        var input = new PCodeDocument(PCodeModel.Int32, [new(Opcode.Lit, 0, 0)], [new(PCodeModel.Int32, -1)]);
        Assert.True(PCodeFile.SaveV1(Target, input, default).Success);
        var bytes = File.ReadAllBytes(Target);
        Assert.Equal("54504C3001010100000001000000" + "000000000000000000" + "01FFFFFFFFFFFFFFFF",
            Convert.ToHexString(bytes));
        bytes[^1] = 0;
        File.WriteAllBytes(Target, bytes);
        var error = PCodeFile.LoadV1(Target, default);
        Assert.Equal("PC_FIELD", error.Code);
        Assert.Equal(24, error.Offset);
    }

    [Fact]
    public void PreserveNegativeZeroDuplicatesAndNaNPayloadsOnReplace()
    {
        long[] bits = [long.MinValue, 0x7ff8000000000001L, 0x7ff8000000000002L, long.MinValue];
        var values = bits.Select(b => new PCodeConstant(PCodeModel.Float64, b)).ToArray();
        var input = new PCodeDocument(PCodeModel.Float64, [], values);
        File.WriteAllBytes(Target, [42]);
        Assert.True(PCodeFile.SaveV1(Target, input, default).Success);
        var copy = Assert.IsType<PCodeDocument>(PCodeFile.LoadV1(Target, default).Document);
        Assert.Equal(bits, copy.Constants.Select(value => value.Bits));
        Assert.Single(folder.GetFileSystemInfos());
    }
}
