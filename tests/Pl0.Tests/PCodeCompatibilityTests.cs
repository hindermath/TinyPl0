using System.Diagnostics;
using Pl0.Core;
using Pl0.Ide;

namespace Pl0.Tests;

[Collection("IDE GUI")]
public sealed class PCodeCompatibilityTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private static string Source => CatalogCasesTests.ResolveCasePath("feature_output_bangstmt.pl0", "valid");
    private string Local(string name) => Path.Combine(folder.FullName, name);

    public void Dispose() => folder.Delete(true);

    private void UseV1()
    {
        string path = Local("binary.asm");
        Assert.True(PCodeFile.SaveV1(path, PCodeFormatTests.Exercise(), default).Success);
        Assert.True(PCodeFile.LoadV1(path, default).Success);
        Assert.Throws<FormatException>(() => PCodeSerializer.Parse(File.ReadAllText(path)));
    }

    [Fact]
    public void TextReadersKeepImmediateInt32AndOpcodeNumbersAfterV1()
    {
        UseV1();
        var compilation = new Pl0Compiler().Compile(File.ReadAllText(Source));
        Assert.True(compilation.Success);
        Assert.Equal(Pl0Dialect.Extended, CompilerOptions.Default.Dialect);
        Assert.Equal(41, CatalogCasesTests.LoadCases().Count);
        Instruction[] all =
        [
            new(Opcode.Lit, 0, int.MinValue), new(Opcode.Opr, 0, 0), new(Opcode.Lod, 1, 3),
            new(Opcode.Sto, 1, 4), new(Opcode.Cal, 2, 0), new(Opcode.Int, 0, 5),
            new(Opcode.Jmp, 0, 1), new(Opcode.Jpc, 0, 2)
        ];
        Assert.Equal(Enumerable.Range(0, 8), all.Select(i => (int)i.Op));
        foreach (var list in new IReadOnlyList<Instruction>[] { compilation.Instructions, all })
        {
            string asm = PCodeSerializer.ToAsm(list);
            Assert.Contains("int ", asm);
            foreach (string text in new[] { asm, PCodeSerializer.ToCod(list), asm.Replace("int ", "Inc ") })
            {
                Assert.Equal(list, PCodeSerializer.Parse(text));
                using var reader = new StringReader(text);
                Assert.Equal(list, PCodeSerializer.Parse(reader, 10_000));
            }
        }
    }

    [Fact]
    public void TextBoundsRemainIndependent()
    {
        UseV1();
        var line = "lit 0 42".PadRight(4096);
        Assert.Single(PCodeSerializer.Parse(line));
        Assert.Throws<FormatException>(() => PCodeSerializer.Parse(line + " "));
        string full = string.Concat(Enumerable.Repeat("lit 0 42\n", 10_000));
        Assert.Equal(10_000, PCodeSerializer.Parse(full).Count);
        Assert.Throws<FormatException>(() => PCodeSerializer.Parse(full + "lit 0 42"));
        string limit = new('\n', 1_048_576);
        Assert.Empty(PCodeSerializer.Parse(limit));
        Assert.Throws<FormatException>(() => PCodeSerializer.Parse(limit + "\n"));
        Assert.Throws<ArgumentOutOfRangeException>(() => PCodeSerializer.Parse(new StringReader(""), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => PCodeSerializer.Parse(new StringReader(""), 100_001));
        Assert.Single(PCodeSerializer.Parse(new StringReader("Inc 0 3"), 100_000));
    }

    [Fact]
    public async Task CliAndIdeTextExportsRunInCliAndIdeRunsFromMemory()
    {
        UseV1();
        string source = Local("exercise.pl0");
        File.Copy(Source, source);
        await Cli("compile", source, "--out", Local("demo.asm"));
        string cod = await Cli("compile", source, "--emit", "cod", "--out", Local("demo-copy.asm"));
        File.WriteAllText(Local("demo.cod"), cod);
        Assert.False(File.Exists(Local("exercise.pcode")));
        Assert.Equal(File.ReadAllBytes(Local("demo.asm")), File.ReadAllBytes(Local("demo-copy.asm")));

        using var view = new IdeMainView(new ExportDialogs(folder.FullName), new PhysicalIdeFileStorage());
        view.SourceEditor.Text = File.ReadAllText(source);
        var compilation = view.CompileSource();
        Assert.True(compilation.Success);
        Assert.True(view.RunCompiledCode());
        Assert.Equal("42", view.RuntimeOutput.Text?.ToString());
        Assert.True(view.ExportCompiledCode(IdeEmitMode.Asm));
        Assert.True(view.ExportCompiledCode(IdeEmitMode.Cod));

        foreach (string name in new[] { "demo.asm", "demo.cod", "ide.asm", "ide.cod" })
        {
            string text = File.ReadAllText(Local(name)).TrimEnd();
            string expected = name.EndsWith(".asm", StringComparison.Ordinal)
                ? PCodeSerializer.ToAsm(compilation.Instructions)
                : PCodeSerializer.ToCod(compilation.Instructions);
            Assert.Equal(expected, text);
            Assert.Equal("42", (await Cli("run-pcode", Local(name))).Trim());
        }
    }

    private sealed class ExportDialogs(string directory) : IIdeFileDialogService
    {
        public string? ShowOpenDialog() => null;
        public string? ShowSaveDialog(string? currentPath) => null;
        public string ShowExportDialog(IdeEmitMode mode, string? suggestedPath) =>
            Path.Combine(directory, mode == IdeEmitMode.Asm ? "ide.asm" : "ide.cod");
    }

    private static async Task<string> Cli(params string[] args)
    {
        // Eigener Prozess isoliert Konsole und Exitcode. / A separate process isolates console and exit status.
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, RedirectStandardOutput = true };
        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Pl0.Cli.dll"));
        foreach (string argument in args) start.ArgumentList.Add(argument);
        using var process = Process.Start(start)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            string output = await process.StandardOutput.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            Assert.Equal(0, process.ExitCode);
            return output;
        }
        finally
        {
            if (!process.HasExited) process.Kill();
        }
    }
}
