namespace Pl0.Vm;

/// <summary>
/// Meldung der virtuellen Maschine. / Diagnostic from the virtual machine.
/// </summary>
/// <param name="Code">Diagnosenummer. / Diagnostic code.</param>
/// <param name="Message">Meldungstext. / Diagnostic message.</param>
public readonly record struct VmDiagnostic(int Code, string Message);
