using System.Buffers.Binary;
using System.Reflection;
using Pl0.Core;

namespace Pl0.Tests;

public sealed class PCodeValidationTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private string Target => Path.Combine(folder.FullName, "sample.cod");
    private readonly CompilerOptions settings = CompilerOptions.Default with { };

    public void Dispose() => folder.Delete(true);

    private byte[] Original()
    {
        Assert.True(PCodeFile.SaveV1(Target, PCodeFormatTests.Exercise(), default).Success);
        return File.ReadAllBytes(Target);
    }

    private void Reject(byte[] input, string code, int offset)
    {
        File.WriteAllBytes(Target, input);
        var result = PCodeFile.LoadV1(Target, default);
        Assert.False(result.Success);
        Assert.Null(result.Document);
        Assert.Equal(code, result.Code);
        Assert.Equal(offset, result.Offset);
        Assert.Null(result.Operation);
        Assert.Equal(input, File.ReadAllBytes(Target));
        Assert.Equal(settings, CompilerOptions.Default);
    }

    [Fact]
    public void FiveIndependentFaults()
    {
        var original = Original();
        var copy = original.ToArray();
        BinaryPrimitives.WriteUInt32LittleEndian(copy.AsSpan(6), 10_001);
        Reject(copy, "PC_SIZE", 6);
        copy = original.ToArray();
        copy[46] = 2;
        Reject(copy, "PC_REF", 46);
        copy = original.ToArray();
        copy[4] = 2;
        Reject(copy, "PC_VERSION", 4);
        Reject(original[..67], "PC_EOF", 67);
        copy = original.ToArray();
        copy[5] = 1;
        Reject(copy, "PC_MODEL", 50);
    }

    [Fact]
    public void FirstInvalidFieldWinsEvenWhenLaterDataIsMissing()
    {
        var bytes = Original();
        for (int length = 0; length < bytes.Length; length++)
        {
            Reject(bytes[..length], "PC_EOF", length);
        }
        Reject([.. bytes, 42], "PC_EXTRA", 68);
        Reject("lit 0 42"u8.ToArray(), "PC_MAGIC", 0);
        foreach (var (position, value, code, offset) in new[]
        {
            (5, 3, "PC_MODEL", 5), (14, 8, "PC_FIELD", 14), (18, 128, "PC_FIELD", 15),
            (19, 4, "PC_REF", 19), (31, 255, "PC_REF", 28), (40, 255, "PC_FIELD", 37),
            (59, 0, "PC_MODEL", 59)
        })
        {
            var copy = bytes[..(position == 19 ? 23 : position + 1)];
            copy[position] = (byte)value;
            Reject(copy, code, offset);
        }
    }

    [Fact]
    public void InvalidDocumentsLeaveExistingTargetUntouched()
    {
        var original = Original();
        void Fail(PCodeDocument document, string code, int offset)
        {
            var result = PCodeFile.SaveV1(Target, document, default);
            Assert.Equal(code, result.Code);
            Assert.Equal(offset, result.Offset);
            Assert.Null(result.Document);
            Assert.Equal(original, File.ReadAllBytes(Target));
            Assert.Single(folder.GetFileSystemInfos());
            Assert.Equal(settings, CompilerOptions.Default);
        }

        Fail(new((PCodeModel)0, [], []), "PC_MODEL", 5);
        Fail(new(PCodeModel.Int32, [], [new(PCodeModel.Float64, 0)]), "PC_MODEL", 14);
        Fail(new(PCodeModel.Int32, [], [new(PCodeModel.Int32, 0xffffffffL)]), "PC_FIELD", 15);
        Fail(new(PCodeModel.Int32, [], [new(PCodeModel.Int32, (long)int.MinValue - 1)]), "PC_FIELD", 15);
        Fail(new(PCodeModel.Int32, [new((Opcode)(-1), 0, 0)], []), "PC_FIELD", 14);
        Fail(new(PCodeModel.Int32, [new((Opcode)256, 0, 0)], []), "PC_FIELD", 14);
        Fail(new(PCodeModel.Int32, [new(Opcode.Int, -1, 0)], []), "PC_FIELD", 15);
        foreach (var op in new[] { Opcode.Lit, Opcode.Cal, Opcode.Jmp, Opcode.Jpc })
        {
            Fail(new(PCodeModel.Int32, [new(op, 0, 1)], []), "PC_REF", 19);
        }
        foreach (var op in new[] { Opcode.Opr, Opcode.Int, Opcode.Lod, Opcode.Sto })
        {
            Fail(new(PCodeModel.Int32, [new(op, 0, -1)], []), "PC_FIELD", 19);
        }
    }

    [Fact]
    public void CancellationAndIoReportOnlyOperation()
    {
        var original = Original();
        var cancelled = new CancellationToken(true);
        var load = PCodeFile.LoadV1(Target, cancelled);
        Assert.Equal("PC_CANCEL", load.Code);
        Assert.Equal("read", load.Operation);
        Assert.Null(load.Document);
        var save = PCodeFile.SaveV1(Target, PCodeFormatTests.Exercise(), cancelled);
        Assert.Equal("PC_CANCEL", save.Code);
        Assert.Equal("write", save.Operation);
        var missing = PCodeFile.LoadV1(Target + ".missing", default);
        Assert.Equal("PC_IO", missing.Code);
        Assert.Equal("read", missing.Operation);
        Assert.Null(missing.Document);
        // Ein ungültiger Pfad darf weder Nutzdaten preisgeben noch das Ziel ändern.
        // An invalid path must neither disclose data nor change the target.
        var invalidPath = Target + "\0";
        var invalidRead = PCodeFile.LoadV1(invalidPath, default);
        Assert.Equal("PC_IO", invalidRead.Code);
        Assert.Equal("read", invalidRead.Operation);
        Assert.Null(invalidRead.Document);
        var invalidWrite = PCodeFile.SaveV1(invalidPath, PCodeFormatTests.Exercise(), default);
        Assert.Equal("PC_IO", invalidWrite.Code);
        Assert.Equal("write", invalidWrite.Operation);
        var blocked = PCodeFile.SaveV1(folder.FullName, PCodeFormatTests.Exercise(), default);
        Assert.Equal("PC_IO", blocked.Code);
        Assert.Equal("replace", blocked.Operation);
        Assert.Equal(original, File.ReadAllBytes(Target));
        Assert.Single(folder.GetFileSystemInfos());
        Assert.Equal(settings, CompilerOptions.Default);
    }

    [Fact]
    public void InterruptedWriterCleansOnlyItsOwnFile()
    {
        // Fehler ohne Zeitrennen auslösen, ohne öffentliche Testschalter.
        // Inject faults deterministically without exposing public test switches.
        var original = Original();
        string other = Target + ".tmp";
        File.WriteAllBytes(other, [9]);
        var method = typeof(PCodeFile).GetMethod("WriteAtomically", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);
        var save = method.CreateDelegate<Func<string, CancellationToken, Action<BinaryWriter>, PCodeFileResult>>();
        foreach (bool cancel in new[] { true, false })
        {
            using var source = new CancellationTokenSource();
            var result = save(Target, source.Token, writer =>
            {
                writer.Write(42);
                Assert.Equal(original, File.ReadAllBytes(Target));
                if (!cancel) throw new IOException("private");
                source.Cancel();
            });
            Assert.Equal(cancel ? "PC_CANCEL" : "PC_IO", result.Code);
            Assert.Equal(cancel ? "replace" : "write", result.Operation);
            Assert.Null(result.Document);
            Assert.Equal(original, File.ReadAllBytes(Target));
            Assert.Equal(new byte[] { 9 }, File.ReadAllBytes(other));
            Assert.Equal(2, folder.GetFileSystemInfos().Length);
            Assert.Equal(settings, CompilerOptions.Default);
        }
    }
}
