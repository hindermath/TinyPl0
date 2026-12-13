using System.Globalization;
using Pl0.Core;

namespace Pl0.Vm;

/// <summary>Führt PL/0-P-Code auf der gemeinsamen Stack-VM aus. / Executes PL/0 P-Code on the shared stack VM.</summary>
/// <remarks>
/// Datenbefehle dürfen die beiden Verweise und die Rücksprungadresse eines aktiven
/// Aufrufs weder lesen noch ändern. Diagnose 99 beendet den Lauf vor der Wirkung.
/// Data instructions cannot read or change either link or the return address of an
/// active call. Diagnostic 99 stops execution before the operation takes effect.
/// </remarks>
public sealed class VirtualMachine
{
    /// <summary>Führt ein Programm mit dem bisherigen Vertrag aus. / Runs a program with the previous contract.</summary>
    /// <param name="program">P-Code-Programm. / P-Code program.</param>
    /// <param name="io">Host-Ein-/Ausgabe. / Host input/output.</param>
    /// <param name="options">VM-Optionen. / VM options.</param>
    /// <returns>Das terminale Ausführungsergebnis. / The terminal execution result.</returns>
    /// <exception cref="CultureNotFoundException">Die Diagnosesprache ist ungültig. / The diagnostic language is invalid.</exception>
    public VmExecutionResult Run(IReadOnlyList<Instruction> program, IPl0Io? io = null,
        VirtualMachineOptions? options = null) => Run(program, io, options, default);

    /// <summary>Führt ein Programm mit Abbruchunterstützung aus. / Runs a program with cancellation support.</summary>
    /// <param name="program">P-Code-Programm. / P-Code program.</param>
    /// <param name="io">Host-Ein-/Ausgabe. / Host input/output.</param>
    /// <param name="options">VM-Optionen. / VM options.</param>
    /// <param name="cancellationToken">Abbruchsignal. / Cancellation signal.</param>
    /// <returns>Das terminale Ausführungsergebnis. / The terminal execution result.</returns>
    /// <exception cref="CultureNotFoundException">Die Diagnosesprache ist ungültig. / The diagnostic language is invalid.</exception>
    public VmExecutionResult Run(IReadOnlyList<Instruction> program, IPl0Io? io,
        VirtualMachineOptions? options, CancellationToken cancellationToken)
    {
        var session = VmExecutionSession.Create(
            program,
            io ?? new ConsolePl0Io(),
            options ?? VirtualMachineOptions.Default,
            cancellationToken,
            captureStepSnapshots: false);
        while (session.IsRunning) _ = session.ExecuteNext();
        return session.ToExecutionResult();
    }
}
