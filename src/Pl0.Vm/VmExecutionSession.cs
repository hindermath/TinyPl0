using System.Globalization;
using System.Resources;
using Pl0.Core;

namespace Pl0.Vm;

// Diese Session ist die einzige Stelle, die Opcodes und OPR-Codes dekodiert.
// This session is the only place that decodes opcodes and OPR codes.
internal sealed class VmExecutionSession
{
    private const int RuntimeCode = 99;
    private const int InputEofCode = 98;
    private const int InputFormatCode = 97;
    private const int DivisionCode = 206;
    private const int IntegerDivisionOverflowCode = 212;
    private static readonly int[] AllowedOprCodes = [0, 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 12, 13, 14, 15];

    private Instruction[] program;
    private readonly IPl0Io io;
    private readonly VirtualMachineOptions options;
    private readonly ResourceManager messages;
    private readonly CultureInfo culture;
    private readonly CancellationToken initializationToken;
    private readonly bool captureStepSnapshots;
    private readonly List<VmDiagnostic> diagnostics = [];
    private VmSlot[] stack = [];
    private readonly Stack<(int Base, int Parent, int Caller, int Return)> calls = new();
    private int p;
    private int b;
    private int t;
    private int rootReservation;
    private int executedInstructions;
    private VmStepResult? terminalResult;

    private VmExecutionSession(Instruction[] program, IPl0Io io, VirtualMachineOptions options,
        ResourceManager messages, CultureInfo culture, CancellationToken initializationToken,
        bool captureStepSnapshots)
    {
        this.program = program;
        this.io = io;
        this.options = options;
        this.messages = messages;
        this.culture = culture;
        this.initializationToken = initializationToken;
        this.captureStepSnapshots = captureStepSnapshots;
    }

    internal VmState State { get; private set; } = new(0, 0, 0, [], null, 0);
    internal bool IsRunning => terminalResult is null;

    internal static VmExecutionSession Create(IReadOnlyList<Instruction>? source, IPl0Io io,
        VirtualMachineOptions options, CancellationToken cancellationToken,
        bool captureStepSnapshots = true)
    {
        ResourceManager messages = options.Messages ?? Pl0VmMessages.ResourceManager;
        CultureInfo culture = CultureInfo.GetCultureInfo(options.Language);
        IReadOnlyList<VmDiagnostic> optionDiagnostics = VirtualMachineOptionsValidator.Validate(options, messages, culture);
        var session = new VmExecutionSession(
            [], io, options, messages, culture, cancellationToken, captureStepSnapshots);
        if (optionDiagnostics.Count > 0)
        {
            session.Complete(VmCompletionReason.InvalidConfiguration, optionDiagnostics, session.State);
            return session;
        }

        IReadOnlyList<VmDiagnostic> programDiagnostics = ValidateProgram(source, options, messages, culture, out session.program);
        if (programDiagnostics.Count > 0)
        {
            session.Complete(VmCompletionReason.InvalidProgram, programDiagnostics, session.State);
            return session;
        }

        session.stack = new VmSlot[options.StackSize + 1];
        session.b = 1;
        session.State = session.CaptureState();
        return session;
    }

    internal VmStepResult ExecuteNext(CancellationToken stepToken = default)
    {
        if (terminalResult is not null)
            return terminalResult;

        if (initializationToken.IsCancellationRequested || stepToken.IsCancellationRequested)
            return Complete(VmCompletionReason.Cancelled,
                [VirtualMachineOptionsValidator.Cancelled(messages, culture)], State);

        if (executedInstructions >= options.InstructionBudget)
            return Complete(VmCompletionReason.InstructionBudgetExceeded,
                [VirtualMachineOptionsValidator.BudgetExceeded(messages, culture)], State);

        if (p < 0 || p >= program.Length)
            return Complete(VmCompletionReason.RuntimeFault,
                [LocalizedDiagnostic(RuntimeCode, "Vm_E99_IPOutOfRange",
                    "Befehlszeiger außerhalb des Bereichs: {0}.",
                    "Instruction pointer out of range: {0}.", p)], State);

        Instruction instruction = program[p];
        // Alle Prüfungen liegen vor der ersten Änderung. Bei Fehler bleibt der Stapel gültig.
        // All checks precede mutation, so the stack remains valid on failure.
        p++;
        executedInstructions++;

        VmCompletionReason? fault = Dispatch(instruction);
        if (fault.HasValue)
            return Complete(fault.Value, diagnostics, State);

        rootReservation = Math.Min(rootReservation, t);
        State = CaptureState();
        if (p == 0)
            return Complete(VmCompletionReason.Halted, diagnostics, State);

        return new VmStepResult(State, VmStepStatus.Running, diagnostics,
            VmCompletionReason.Running, executedInstructions);
    }

    internal VmExecutionResult ToExecutionResult()
    {
        VmStepResult result = terminalResult ?? ExecuteNext();
        int[] fullStack = result.State.Stack;
        int safeTop = Math.Clamp(result.State.T, 0, Math.Max(0, fullStack.Length - 1));
        int[] compact = fullStack.Length == 0 ? [] : fullStack[..(safeTop + 1)];
        return new VmExecutionResult(compact, safeTop, result.Diagnostics, result.Reason,
            result.ExecutedInstructions, result.State);
    }

    private static IReadOnlyList<VmDiagnostic> ValidateProgram(IReadOnlyList<Instruction>? program,
        VirtualMachineOptions options, ResourceManager messages, CultureInfo culture, out Instruction[] validated)
    {
        validated = [];
        List<VmDiagnostic> result = [];
        if (program is null)
        {
            result.Add(VirtualMachineOptionsValidator.ProgramError("null", messages, culture));
            return result;
        }
        int length = program.Count;
        if (length == 0)
        {
            result.Add(new VmDiagnostic(RuntimeCode, string.Format(culture,
                messages.GetString("Vm_E99_IPOutOfRange", culture) ??
                (culture.TwoLetterISOLanguageName == "de"
                    ? "Befehlszeiger außerhalb des Bereichs: {0}."
                    : "Instruction pointer out of range: {0}."), 0)));
            return result;
        }
        if (length < 0 || length > options.MaximumProgramLength)
        {
            result.Add(VirtualMachineOptionsValidator.ProgramError(
                $"length {length}; allowed 1..{options.MaximumProgramLength}", messages, culture));
            return result;
        }

        // Den geprüften Befehl behalten. Ein zweites Lesen könnte andere Daten liefern.
        // Keep the checked instruction. Reading the host twice could yield different data.
        validated = new Instruction[length];
        for (int index = 0; index < length; index++)
        {
            Instruction instruction = program[index];
            validated[index] = instruction;
            string? detail = null;
            if (!Enum.IsDefined(instruction.Op))
            {
                result.Add(new VmDiagnostic(VirtualMachineOptionsValidator.ProgramDiagnosticCode,
                    string.Format(culture, messages.GetString("Vm_E99_UnsupportedOpcode", culture) ??
                        (culture.TwoLetterISOLanguageName == "de"
                            ? "Nicht unterstützter Opcode: {0}."
                            : "Unsupported opcode: {0}."), instruction.Op)));
                continue;
            }
            else if (instruction.Level is < 0 or > 3)
                detail = $"instruction {index}: level {instruction.Level}";
            else if (instruction.Op == Opcode.Opr && !AllowedOprCodes.Contains(instruction.Argument))
            {
                result.Add(new VmDiagnostic(VirtualMachineOptionsValidator.ProgramDiagnosticCode,
                    string.Format(culture, messages.GetString("Vm_E99_UnsupportedOpr", culture) ??
                        (culture.TwoLetterISOLanguageName == "de"
                            ? "Nicht unterstützter OPR-Code: {0}."
                            : "Unsupported OPR code: {0}."), instruction.Argument)));
                continue;
            }
            else if (instruction.Op is Opcode.Lod or Opcode.Sto or Opcode.Int && instruction.Argument < 0)
                detail = $"instruction {index}: negative argument {instruction.Argument}";
            else if (instruction.Op is Opcode.Cal or Opcode.Jmp or Opcode.Jpc &&
                     (instruction.Argument < 0 || instruction.Argument >= length))
                detail = $"instruction {index}: target {instruction.Argument}";
            if (detail is not null)
                result.Add(VirtualMachineOptionsValidator.ProgramError(detail, messages, culture));
        }
        return result;
    }

    private VmCompletionReason? Dispatch(Instruction instruction)
    {
        switch (instruction.Op)
        {
            case Opcode.Lit:
                if (!CanPush()) return VmCompletionReason.StackFault;
                stack[++t] = new(instruction.Argument);
                return null;
            case Opcode.Opr:
                return ExecuteOpr(instruction.Argument);
            case Opcode.Lod:
                {
                    int baseAddress = ResolveBase(instruction.Level);
                    if (diagnostics.Count > 0 || !CanPush()) return VmCompletionReason.StackFault;
                    long candidate = (long)baseAddress + instruction.Argument;
                    if (!IsData(candidate)) return StackFault(
                        "Vm_E99_InvalidLodIndex",
                        "Ungültiger LOD-Zugriff bei Stack-Index {0}.",
                        "Invalid LOD access at stack index {0}.", candidate);
                    stack[t + 1] = stack[(int)candidate];
                    t++;
                    return null;
                }
            case Opcode.Sto:
                {
                    int baseAddress = ResolveBase(instruction.Level);
                    if (diagnostics.Count > 0) return VmCompletionReason.StackFault;
                    long candidate = (long)baseAddress + instruction.Argument;
                    if (!IsData(candidate)) return StackFault(
                        "Vm_E99_InvalidStoIndex",
                        "Ungültiger STO-Zugriff bei Stack-Index {0}.",
                        "Invalid STO access at stack index {0}.", candidate);
                    if (!TryPeek(t, allowTransport: true)) return VmCompletionReason.StackFault;
                    if (options.EnableStoreTrace && !TryWrite(stack[t])) return VmCompletionReason.IoFault;
                    stack[(int)candidate] = stack[t];
                    t--;
                    return null;
                }
            case Opcode.Cal:
                {
                    int staticBase = ResolveBase(instruction.Level);
                    if (diagnostics.Count > 0) return VmCompletionReason.StackFault;
                    // Auch vor dem ersten Int eines Aufrufs sind diese Plätze belegt.
                    // A call owns its slots even before its first Int.
                    if (!IsData((long)t + 1) || !IsData((long)t + 2) || !IsData((long)t + 3)) return StackFault(
                        "Vm_E99_StackOverflowCallFrame",
                        "Stack-Überlauf beim Erstellen eines Aufrufrahmens.",
                        "Stack overflow while creating call frame.");
                    calls.Push((t + 1, staticBase, b, p));
                    stack[t + 1] = new(staticBase, IsControl: true);
                    stack[t + 2] = new(b, IsControl: true);
                    stack[t + 3] = new(p, IsControl: true);
                    b = t + 1; p = instruction.Argument;
                    return null;
                }
            case Opcode.Int:
                if (instruction.Argument > options.StackSize - t) return StackFault(
                    "Vm_E99_StackOverflowInt", "Stack-Überlauf bei INT.", "Stack overflow on INT.");
                // Drei Werte allein bilden keinen Hauptrahmen. Cal kann ebenfalls bei 1 beginnen.
                // Three values alone do not form main's frame. Cal can also start at 1.
                if (calls.Count == 0 && t == rootReservation && rootReservation < 3)
                {
                    rootReservation = Math.Min(3, t + instruction.Argument);
                    if (rootReservation == 3)
                        Array.Fill(stack, new VmSlot(0, IsControl: true), 1, 3);
                }
                t += instruction.Argument;
                return null;
            case Opcode.Jmp:
                p = instruction.Argument;
                return null;
            case Opcode.Jpc:
                if (!TryPeek(t)) return VmCompletionReason.StackFault;
                if (stack[t].Integer == 0) p = instruction.Argument;
                t--;
                return null;
            default:
                return RuntimeFaultReason($"opcode {(int)instruction.Op}");
        }
    }

    private VmCompletionReason? ExecuteOpr(int code)
    {
        switch (code)
        {
            case 0:
                return ExecuteReturn();
            case 1:
                if (!TryPeek(t)) return VmCompletionReason.StackFault;
                stack[t] = new(-stack[t].Integer); return null;
            case 2: return Binary((x, y) => x + y);
            case 3: return Binary((x, y) => x - y);
            case 4: return Binary((x, y) => x * y);
            case 5:
                if (!TryPeek(t) || !TryPeek(t - 1)) return VmCompletionReason.StackFault;
                int divisor = stack[t].Integer;
                int dividend = stack[t - 1].Integer;
                if (divisor == 0)
                {
                    diagnostics.Add(new VmDiagnostic(DivisionCode,
                        messages.GetString("Vm_E206_DivisionByZero", culture) ?? "Division by zero."));
                    return VmCompletionReason.ArithmeticFault;
                }
                // DE: Genau diese Operanden sind die einzige vorzeichenbehaftete
                // Division, die Int32 nicht darstellen kann. Die Prüfung muss vor
                // jeder Stack-Mutation erfolgen, damit Step einen gültigen Zustand
                // behält und keine CLR-Ausnahme die VM-Grenze verlässt.
                // EN: These operands are the only signed division that Int32 cannot
                // represent. Check them before mutating the stack so Step preserves
                // valid state and no CLR exception escapes the VM boundary.
                if (dividend == int.MinValue && divisor == -1)
                {
                    diagnostics.Add(LocalizedDiagnostic(IntegerDivisionOverflowCode,
                        "Vm_E212_IntegerDivisionOverflow",
                        "Ganzzahlige Division ist übergelaufen.",
                        "Integer division overflow."));
                    return VmCompletionReason.ArithmeticFault;
                }
                t--; stack[t] = new(dividend / divisor); return null;
            case 6:
                if (!TryPeek(t)) return VmCompletionReason.StackFault;
                stack[t] = new(Math.Abs(stack[t].Integer % 2)); return null;
            case 8: return Binary((x, y) => x == y ? 1 : 0);
            case 9: return Binary((x, y) => x != y ? 1 : 0);
            case 10: return Binary((x, y) => x < y ? 1 : 0);
            case 11: return Binary((x, y) => x >= y ? 1 : 0);
            case 12: return Binary((x, y) => x > y ? 1 : 0);
            case 13: return Binary((x, y) => x <= y ? 1 : 0);
            case 14:
                if (!CanPush()) return VmCompletionReason.StackFault;
                try
                {
                    if (io is IVmTransportIo adapter)
                    {
                        double number = adapter.ReadDouble();
                        if (number != 3.75) throw new FormatException();
                        stack[t + 1] = new(0, Transport: number);
                    }
                    else
                    {
                        stack[t + 1] = new(io.ReadInt());
                    }
                    t++;
                    return null;
                }
                catch (EndOfStreamException)
                { diagnostics.Add(new VmDiagnostic(InputEofCode, messages.GetString("Vm_E98_EndOfInput", culture) ?? "End of input.")); return VmCompletionReason.InputEndOfStream; }
                catch (FormatException)
                { diagnostics.Add(new VmDiagnostic(InputFormatCode, messages.GetString("Vm_E97_InputFormatError", culture) ?? "Invalid input format.")); return VmCompletionReason.InputFormatError; }
                catch (Exception ex) when (IsRecoverableHostException(ex))
                { diagnostics.Add(VirtualMachineOptionsValidator.IoError(messages, culture)); return VmCompletionReason.IoFault; }
            case 15:
                if (!TryPeek(t, allowTransport: true)) return VmCompletionReason.StackFault;
                if (!TryWrite(stack[t])) return VmCompletionReason.IoFault;
                t--; return null;
            default:
                return RuntimeFaultReason($"OPR {code}");
        }
    }

    private VmCompletionReason? ExecuteReturn()
    {
        if (calls.TryPeek(out var frame))
        {
            // Erst nach gültiger Fortsetzung darf der Aufrufer die Plätze erneut belegen.
            // Only a valid continuation lets the caller reuse these slots.
            if (frame.Base != b || frame.Return >= program.Length || stack[b].Integer != frame.Parent ||
                stack[b + 1].Integer != frame.Caller || stack[b + 2].Integer != frame.Return)
                return InvalidReturnFrame();
            calls.Pop();
            ReleaseHeader();
            t = b - 1;
            p = frame.Return;
            b = frame.Caller;
            return null;
        }

        // Ohne Rahmen bleibt Platz 2 ein möglicher Operand. Beim Halt folgen wir ihm nie.
        // Without a frame slot 2 may be an operand. Never follow it on halt.
        if (stack[3].Transport.HasValue || stack[2].Transport.HasValue)
            return InvalidReturnFrame();
        if (stack[3].Integer != 0)
        {
            if (!IsValidStackIndex(stack[2].Integer)) return InvalidReturnFrame();
            if (stack[3].Integer < 0 || stack[3].Integer >= program.Length)
            {
                diagnostics.Add(LocalizedDiagnostic(RuntimeCode, "Vm_E99_IPOutOfRange",
                    "Befehlszeiger außerhalb des Bereichs: {0}.", "Instruction pointer out of range: {0}.", stack[3].Integer));
                return VmCompletionReason.RuntimeFault;
            }
            return InvalidReturnFrame();
        }
        ReleaseHeader();
        t = 0;
        p = 0;
        b = stack[2].Integer;
        return null;
    }

    private void ReleaseHeader()
    {
        for (int i = b; i < b + 3; i++)
            stack[i] = stack[i] with { IsControl = false };
    }

    private VmCompletionReason InvalidReturnFrame() =>
        StackFault("Vm_E99_InvalidReturnFrame",
            "Ungültiger Aufrufrahmen bei der Rückkehr: Basiszeiger {0}.",
            "Invalid call frame during return: base pointer {0}.", b);

    private VmCompletionReason? Binary(Func<int, int, int> operation)
    {
        if (!TryPeek(t) || !TryPeek(t - 1)) return VmCompletionReason.StackFault;
        t--; stack[t] = new(operation(stack[t].Integer, stack[t + 1].Integer)); return null;
    }

    private int ResolveBase(int level)
    {
        int baseAddress = b;
        while (level-- > 0)
        {
            int parent = stack[baseAddress].Integer;
            if (!stack[baseAddress].IsControl || !IsValidStackIndex(parent) ||
                parent >= baseAddress || !stack[parent].IsControl)
            {
                StackFault("Vm_E99_InvalidBasePointer",
                    "Ungültiger Basiszeiger beim Auflösen der Ebene: {0}.",
                    "Invalid base pointer while resolving level: {0}.", baseAddress);
                return 0;
            }
            baseAddress = parent;
        }
        return baseAddress;
    }

    private bool IsData(long index) => IsValidStackIndex(index) && !stack[(int)index].IsControl;

    private bool CanPush()
    {
        long target = (long)t + 1;
        if (IsData(target)) return true;
        if (IsValidStackIndex(target))
            StackFault("Vm_E99_ControlSlot", "Steuerplatz {0} ist geschützt.", "Protected control slot {0}.", target);
        else
            StackFault("Vm_E99_StackOverflow", "Stack-Überlauf.", "Stack overflow.");
        return false;
    }

    private bool TryPeek(int index, bool allowTransport = false)
    {
        // Vor Int liegt T noch im Aufrufer. Dessen Operanden bleiben dort.
        // Before Int, T still points into the caller. Leave its operands there.
        if (index >= b && IsData(index))
        {
            if (allowTransport || !stack[index].Transport.HasValue) return true;
            StackFault("Vm_E99_IntegerRequired", "Ganzzahl als Operand erforderlich.", "Integer operand required.");
            return false;
        }
        StackFault("Vm_E99_StackUnderflow", "Stack-Unterlauf.", "Stack underflow.");
        return false;
    }

    private bool TryWrite(VmSlot value)
    {
        try
        {
            if (value.Transport is double number)
                ((IVmTransportIo)io).WriteDouble(number);
            else
                io.WriteInt(value.Integer);
            return true;
        }
        catch (Exception ex) when (IsRecoverableHostException(ex))
        { diagnostics.Add(VirtualMachineOptionsValidator.IoError(messages, culture)); return false; }
    }

    private static bool IsRecoverableHostException(Exception exception) =>
        exception is not OutOfMemoryException and not StackOverflowException and not AccessViolationException;
    private bool IsValidStackIndex(long index) => index >= 1 && index <= options.StackSize;

    private VmCompletionReason StackFault(
        string resourceKey,
        string germanFallback,
        string englishFallback,
        params object[] arguments)
    {
        if (diagnostics.Count == 0 || diagnostics[^1].Code != RuntimeCode)
            diagnostics.Add(LocalizedDiagnostic(RuntimeCode, resourceKey,
                germanFallback, englishFallback, arguments));
        return VmCompletionReason.StackFault;
    }

    private VmDiagnostic LocalizedDiagnostic(
        int code,
        string resourceKey,
        string germanFallback,
        string englishFallback,
        params object[] arguments)
    {
        string template = messages.GetString(resourceKey, culture) ??
            (culture.TwoLetterISOLanguageName == "de" ? germanFallback : englishFallback);
        return new VmDiagnostic(code, string.Format(culture, template, arguments));
    }

    private VmCompletionReason RuntimeFaultReason(string detail)
    {
        diagnostics.Add(new VmDiagnostic(RuntimeCode,
            culture.TwoLetterISOLanguageName == "de" ? $"VM-Laufzeitfehler: {detail}." : $"VM runtime fault: {detail}."));
        return VmCompletionReason.RuntimeFault;
    }

    private VmStepResult Complete(VmCompletionReason reason, IEnumerable<VmDiagnostic> source, VmState state)
    {
        if (terminalResult is not null) return terminalResult;
        State = captureStepSnapshots && state.ExecutedInstructions == executedInstructions
            ? state
            : new VmState(state.P, state.B, state.T, state.Slots, state.CurrentInstruction,
                executedInstructions, cloneStack: false);
        VmStepStatus status = reason == VmCompletionReason.Halted ? VmStepStatus.Halted : VmStepStatus.Error;
        terminalResult = new VmStepResult(State, status, source.ToArray(), reason, executedInstructions);
        return terminalResult;
    }

    private VmState CaptureState()
    {
        Instruction? current = p >= 0 && p < program.Length ? program[p] : null;
        // Batch-Ausführung veröffentlicht keine Zwischenzustände und darf daher
        // dieselbe interne Stack-Instanz bis zum terminalen Ergebnis betrachten.
        // Batch execution exposes no intermediate states, so it may view the same
        // internal stack instance until the terminal result is materialized.
        return new VmState(
            p, b, t, stack, current, executedInstructions,
            cloneStack: captureStepSnapshots);
    }
}
