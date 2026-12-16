using Pl0.Core;
using Pl0.Vm;

namespace Pl0.Tests;

public sealed class PackageWorkflowContractTests
{
    [Fact]
    public void Ci_Uses_Three_Platforms_And_Package_Consumer_Gate()
    {
        string workflow = File.ReadAllText(Path.Combine(RepoRoot, ".github", "workflows", "ci.yml"));
        Assert.Contains("matrix:", workflow);
        Assert.Contains("ubuntu-24.04", workflow);
        Assert.Contains("windows-2025", workflow);
        Assert.Contains("macos-15", workflow);
        Assert.Contains("Test-NuGetPackages.ps1", workflow);
        Assert.Contains("package-validation.json", workflow);
    }

    [Fact]
    public void Release_Uses_Pinned_Oidc_And_Fail_Closed_Paired_Publishing()
    {
        string workflow = File.ReadAllText(Path.Combine(RepoRoot, ".github", "workflows", "release-please.yml"));
        string[] pins =
        [
            "googleapis/release-please-action@668c1de704f17c706ec89857d41bc761a4835d9a",
            "actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1",
            // DE: Der neue Pin wurde gegen das offizielle v6.1.0-Tag geprueft.
            // EN: The new pin was verified against the official v6.1.0 tag.
            "actions/setup-dotnet@0f4a354dd5547a28c70b7853dbd95d5b67886e73",
            "actions/upload-artifact@cf430e030ddbb5b0abf93d22962f4752f3646cd9",
            "actions/download-artifact@9000827ccba6bdab643e8b6fd33ac0654aef8333",
            "NuGet/login@8d196754b4036150537f80ac539e15c2f1028841",
            "actions/attest@1e69f48acb82d1966a394da916b4c1698aa569d6"
        ];
        foreach (string pin in pins) Assert.Contains(pin, workflow);
        Assert.Contains("environment: nuget-release", workflow);
        Assert.Contains("id-token: write", workflow);
        Assert.Contains("Partial publication detected", workflow);
        Assert.Contains("TinyPl0.Core", workflow);
        Assert.Contains("TinyPl0.Vm", workflow);
        Assert.DoesNotContain("--skip-duplicate", workflow);
        // DE: Nur der Login-Schritt darf den Wert für den Paketversand liefern.
        // EN: Only the login step may supply the credential for package publishing.
        var credential = Assert.Single(workflow.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("NUGET_", StringComparison.Ordinal)));
        var variable = credential.Split(':')[0];
        Assert.Matches(@"^NUGET_[A-Z]+_[A-Z]+$", variable);
        Assert.Equal(variable + ": $" + "{{ steps.nuget-login.outputs." + variable + " }}", credential);
        var publish = Assert.Single(workflow.Split('\n')
            .Where(line => line.TrimStart().StartsWith("dotnet nuget push ", StringComparison.Ordinal)));
        Assert.EndsWith(" $env:" + variable, publish.TrimEnd());
        Assert.DoesNotContain("'${{ inputs.", workflow);
        Assert.Contains("VERIFY_VERSION: ${{ inputs.verify_version }}", workflow);
        Assert.Contains("RELEASE_RUN_ID: ${{ inputs.release_run_id }}", workflow);
        Assert.Contains("$env:VERIFY_VERSION", workflow);
        Assert.Contains("$env:RELEASE_RUN_ID", workflow);
    }

    [Fact]
    public void Package_Projects_Use_One_Version_And_Exact_Dependency()
    {
        string core = File.ReadAllText(Path.Combine(RepoRoot, "src", "Pl0.Core", "Pl0.Core.csproj"));
        string vm = File.ReadAllText(Path.Combine(RepoRoot, "src", "Pl0.Vm", "Pl0.Vm.csproj"));
        string version = File.ReadAllText(Path.Combine(RepoRoot, "eng", "TinyPl0.PackageVersion.props"));
        Assert.Matches(
            @"<TinyPl0PackageVersion>\d+\.\d+\.\d+</TinyPl0PackageVersion>",
            version);
        Assert.Contains("<PackageId>TinyPl0.Core</PackageId>", core);
        Assert.Contains("<PackageId>TinyPl0.Vm</PackageId>", vm);
        Assert.Contains("[$(TinyPl0PackageVersion)]", vm);
        Assert.DoesNotContain("Terminal.Gui", core);
        Assert.DoesNotContain("Terminal.Gui", vm);
    }

    [Fact]
    public void Package_Readmes_Are_Bilingual_And_Keep_Safety_Contracts()
    {
        string core = File.ReadAllText(Path.Combine(RepoRoot, "docs", "nuget", "TinyPl0.Core.README.md"));
        string vm = File.ReadAllText(Path.Combine(RepoRoot, "docs", "nuget", "TinyPl0.Vm.README.md"));

        Assert.Contains("## Deutsch", core);
        Assert.Contains("## English", core);
        Assert.Contains("## Deutsch", vm);
        Assert.Contains("## English", vm);
        Assert.True(core.IndexOf("## Deutsch", StringComparison.Ordinal) <
                    core.IndexOf("## English", StringComparison.Ordinal));
        Assert.True(vm.IndexOf("## Deutsch", StringComparison.Ordinal) <
                    vm.IndexOf("## English", StringComparison.Ordinal));
        Assert.Contains("CompilationResult.Success", core);
        Assert.Contains("VmCompletionReason.Halted", vm);
        Assert.Contains("InstructionBudget", vm);
        Assert.Contains("CancellationToken", vm);
        Assert.Contains("IPl0Io", vm);
    }

    [Fact]
    public void Package_Metadata_Contains_Discovery_Tags()
    {
        string core = File.ReadAllText(Path.Combine(RepoRoot, "src", "Pl0.Core", "Pl0.Core.csproj"));
        string vm = File.ReadAllText(Path.Combine(RepoRoot, "src", "Pl0.Vm", "Pl0.Vm.csproj"));

        foreach (string tag in new[] { "compiler-construction", "p-code", "teaching" })
        {
            Assert.Contains(tag, core);
            Assert.Contains(tag, vm);
        }

        Assert.Contains("virtual-machine;vm", vm);
    }

    [Fact]
    public void Package_Readme_Examples_Use_Current_Public_Apis()
    {
        const string source = """
            const answer = 42;
            begin
              ! answer
            end.
            """;
        CompilerOptions compilerOptions = new(Pl0Dialect.Extended, Language: "de");
        CompilationResult compilation = new Pl0Compiler().Compile(source, compilerOptions);
        Assert.True(compilation.Success);

        BufferedPl0Io io = new();
        VirtualMachineOptions vmOptions = new(
            StackSize: 500,
            Language: "de",
            InstructionBudget: 10_000,
            MaximumProgramLength: 1_000);
        VmExecutionResult result = new VirtualMachine().Run(compilation.Instructions, io, vmOptions);

        Assert.Equal(VmCompletionReason.Halted, result.Reason);
        Assert.Equal([42], io.Output);

        Instruction[] program = [new(Opcode.Opr, 0, 0)];
        SteppableVirtualMachine debugger = new();
        debugger.Initialize(program, options: vmOptions);
        VmStepResult step = debugger.Step();
        Assert.Equal(VmCompletionReason.Halted, step.Reason);
    }

    private static string RepoRoot
    {
        get
        {
            DirectoryInfo? directory = new(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "TinyPl0.sln")))
                directory = directory.Parent;
            return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
        }
    }
}
