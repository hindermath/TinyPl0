using System.Collections.Immutable;

namespace Pl0.Core;

/// <summary>Zahlendarstellung der Datei. / Numeric representation in the file.</summary>
public enum PCodeModel : byte
{
    /// <summary>Ganzzahl mit Vorzeichen. / Signed integer.</summary>
    Int32 = 1,
    /// <summary>64 unveränderte IEEE-754-Bits. / 64 unmodified IEEE 754 bits.</summary>
    Float64 = 2
}

/// <summary>Dateibefehl ohne Ausführung. / File instruction without execution.</summary>
/// <param name="Op">Befehlscode. / Operation code.</param>
/// <param name="Level">Lexikalische Ebene ab null. / Non-negative lexical level.</param>
/// <param name="Argument">Bei Lit ein Tabellenindex, sonst Operation, Platz, Anzahl oder Ziel. / Table index for Lit, otherwise operation, slot, count or target.</param>
public readonly record struct PCodeFileInstruction(Opcode Op, int Level, int Argument);

/// <summary>Fester Wert in der Tabelle. / Fixed value in the table.</summary>
/// <param name="Model">Typ des Eintrags. / Entry type.</param>
/// <param name="Bits">Int32 mit erweitertem Vorzeichen oder rohe Float64-Bits. / Sign-extended Int32 or raw Float64 bits.</param>
public readonly record struct PCodeConstant(PCodeModel Model, long Bits);

/// <summary>Unveränderliche Kopie der Dateidaten. / Immutable snapshot of file data.</summary>
public sealed class PCodeDocument
{
    internal const int MaximumCount = 10_000;

    /// <summary>Kopiert beide Folgen in ihrer Reihenfolge. / Copies both sequences in order.</summary>
    /// <param name="model">Zahlendarstellung. / Numeric representation.</param>
    /// <param name="instructions">Dateibefehle. / File instructions.</param>
    /// <param name="constants">Tabelle fester Werte. / Constant table.</param>
    /// <exception cref="ArgumentOutOfRangeException">Mehr als 10 000 Einträge je Folge. / More than 10,000 entries in either sequence.</exception>
    /// <remarks>SaveV1 prüft die Feldwerte vor dem Schreiben. / SaveV1 checks field values before writing.</remarks>
    public PCodeDocument(PCodeModel model, ReadOnlySpan<PCodeFileInstruction> instructions,
        ReadOnlySpan<PCodeConstant> constants)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(instructions.Length, MaximumCount, nameof(instructions));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(constants.Length, MaximumCount, nameof(constants));
        Model = model;
        Instructions = ImmutableArray.Create(instructions);
        Constants = ImmutableArray.Create(constants);
    }

    /// <summary>Formatversion. / Format version.</summary>
    public byte Version => 1;

    /// <summary>Gemeinsamer Zahlentyp. / Shared numeric model.</summary>
    public PCodeModel Model { get; }

    /// <summary>Befehle in Dateireihenfolge. / Instructions in file order.</summary>
    public ImmutableArray<PCodeFileInstruction> Instructions { get; }

    /// <summary>Werte mit Index ab null. / Values with zero-based indices.</summary>
    public ImmutableArray<PCodeConstant> Constants { get; }
}
