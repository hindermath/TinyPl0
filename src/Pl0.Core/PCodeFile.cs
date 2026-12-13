namespace Pl0.Core;

/// <summary>Ergebnis eines Dateizugriffs. / Result of a file operation.</summary>
public sealed class PCodeFileResult
{
    internal PCodeFileResult(string? code = null, int? offset = null, string? operation = null,
        PCodeDocument? document = null)
    {
        Code = code;
        Offset = offset;
        Operation = operation;
        Document = document;
    }

    /// <summary>Schreiben bestätigt oder vollständig gelesen. / Save confirmed or read complete.</summary>
    public bool Success => Code is null;

    /// <summary>Fehlercode, sonst null. / Error code, otherwise null.</summary>
    public string? Code { get; }

    /// <summary>Byte ab null bei Formatfehlern. / Zero-based byte for format errors.</summary>
    public int? Offset { get; }

    /// <summary>Schritt bei Abbruch oder Dateifehler. / Step on cancellation or I/O error.</summary>
    public string? Operation { get; }

    /// <summary>Nur nach erfolgreichem Lesen gesetzt. / Set only after a successful read.</summary>
    public PCodeDocument? Document { get; }
}

/// <summary>Wählt Version 1 pro Aufruf ohne VM-Start. / Selects version 1 per call without starting the VM.</summary>
public static class PCodeFile
{
    /// <summary>Speichert als Version 1. / Saves as version 1.</summary>
    /// <param name="path">Lokales Ziel. / Local destination.</param>
    /// <param name="document">Kopie der Daten. / Data snapshot.</param>
    /// <param name="cancellationToken">Abbruch bis zum Ersetzen. / Cancellation until replacement.</param>
    /// <returns>Bestätigung oder Fehler mit Ort. / Confirmation or error with location.</returns>
    /// <exception cref="ArgumentNullException">Das Dokument fehlt. / The document is null.</exception>
    /// <remarks>Nutze einen eigenen lokalen Ordner. / Use a private local directory.</remarks>
    public static PCodeFileResult SaveV1(string path, PCodeDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (cancellationToken.IsCancellationRequested) return new("PC_CANCEL", operation: "write");
        if (!ValidModel(document.Model)) return new("PC_MODEL", 5);

        int n = document.Instructions.Length;
        int c = document.Constants.Length;
        if (CheckSize(n, c, out _) is { } sizeError) return sizeError;
        int offset = HeaderSize;
        foreach (var instruction in document.Instructions)
        {
            if (cancellationToken.IsCancellationRequested) return new("PC_CANCEL", operation: "write");
            if (!ValidOpcode(instruction.Op)) return new("PC_FIELD", offset);
            if (instruction.Level < 0) return new("PC_FIELD", offset + 1);
            if (ArgumentError(instruction.Op, instruction.Argument, n, c) is { } code)
            {
                return new(code, offset + 5);
            }
            offset += EntrySize;
        }

        foreach (var constant in document.Constants)
        {
            if (cancellationToken.IsCancellationRequested) return new("PC_CANCEL", operation: "write");
            if (constant.Model != document.Model) return new("PC_MODEL", offset);
            if (!ValidBits(constant)) return new("PC_FIELD", offset + 1);
            offset += EntrySize;
        }

        return WriteAtomically(path, cancellationToken, writer => Write(writer, document, cancellationToken));
    }

    /// <summary>Liest nur Version 1. / Reads only version 1.</summary>
    /// <param name="path">Lokale Quelle. / Local source.</param>
    /// <param name="cancellationToken">Abbruch der Prüfung. / Cancels validation.</param>
    /// <returns>Vollständiges Dokument oder Fehler mit Ort. / Complete document or error with location.</returns>
    public static PCodeFileResult LoadV1(string path, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var stream = File.OpenRead(path);
            if (!stream.CanSeek) return new("PC_IO", operation: "read");
            using var reader = new BinaryReader(stream);
            try
            {
                return Read(reader, cancellationToken);
            }
            catch (EndOfStreamException)
            {
                return new("PC_EOF", (int)stream.Position);
            }
        }
        catch (OperationCanceledException)
        {
            return new("PC_CANCEL", operation: "read");
        }
        catch (Exception error) when (IsFileError(error))
        {
            return new("PC_IO", operation: "read");
        }
    }

    private const int HeaderSize = 14;
    private const int EntrySize = 9;

    private static PCodeFileResult Read(BinaryReader reader, CancellationToken token)
    {
        if (reader.ReadUInt32() != 0x304C5054) return new("PC_MAGIC", 0); // TPL0, little endian
        if (reader.ReadByte() != 1) return new("PC_VERSION", 4);
        var model = (PCodeModel)reader.ReadByte();
        if (!ValidModel(model)) return new("PC_MODEL", 5);

        // Der erste Fehler zählt auch bei späterer Kürzung. / The first fault wins even with a later truncation.
        uint n = reader.ReadUInt32();
        if (n > PCodeDocument.MaximumCount) return new("PC_SIZE", 6);
        uint c = reader.ReadUInt32();
        if (CheckSize(n, c, out long length) is { } error) return error;
        var instructions = new PCodeFileInstruction[n];
        var constants = new PCodeConstant[c];
        int offset = HeaderSize;
        for (int i = 0; i < instructions.Length; i++, offset += EntrySize)
        {
            token.ThrowIfCancellationRequested();
            var op = (Opcode)reader.ReadByte();
            if (!ValidOpcode(op)) return new("PC_FIELD", offset);
            int level = reader.ReadInt32();
            if (level < 0) return new("PC_FIELD", offset + 1);
            int argument = reader.ReadInt32();
            if (ArgumentError(op, argument, instructions.Length, constants.Length) is { } code)
            {
                return new(code, offset + 5);
            }
            instructions[i] = new(op, level, argument);
        }

        for (int i = 0; i < constants.Length; i++, offset += EntrySize)
        {
            token.ThrowIfCancellationRequested();
            if ((PCodeModel)reader.ReadByte() != model) return new("PC_MODEL", offset);
            constants[i] = new(model, reader.ReadInt64());
            if (!ValidBits(constants[i])) return new("PC_FIELD", offset + 1);
        }

        if (reader.BaseStream.ReadByte() != -1) return new("PC_EXTRA", (int)length);
        var document = new PCodeDocument(model, instructions, constants);
        token.ThrowIfCancellationRequested();
        return new(document: document);
    }

    private static PCodeFileResult? CheckSize(long n, long c, out long length)
    {
        length = 0;
        if (n > PCodeDocument.MaximumCount) return new("PC_SIZE", 6);
        if (c > PCodeDocument.MaximumCount) return new("PC_SIZE", 10);
        length = checked(HeaderSize + EntrySize * (n + c));
        return null;
    }

    private static bool ValidModel(PCodeModel model) => model is PCodeModel.Int32 or PCodeModel.Float64;

    private static bool ValidOpcode(Opcode op) => op is >= Opcode.Lit and <= Opcode.Jpc;

    private static bool ValidBits(PCodeConstant value) =>
        value.Model == PCodeModel.Float64 || value.Bits is >= int.MinValue and <= int.MaxValue;

    private static string? ArgumentError(Opcode op, int argument, int n, int c) => op switch
    {
        Opcode.Lit => argument < 0 || argument >= c ? "PC_REF" : null,
        Opcode.Cal or Opcode.Jmp or Opcode.Jpc => argument < 0 || argument >= n ? "PC_REF" : null,
        _ => argument < 0 ? "PC_FIELD" : null
    };

    private static bool IsFileError(Exception error) =>
        error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    private static PCodeFileResult WriteAtomically(string path, CancellationToken token, Action<BinaryWriter> write)
    {
        string? owned = null;
        string operation = "write";
        try
        {
            token.ThrowIfCancellationRequested();
            string target = Path.GetFullPath(path);
            string? directory = Path.GetDirectoryName(target);
            if (directory is null) return new("PC_IO", operation: operation);
            string temporary = Path.Combine(directory, Path.GetRandomFileName());
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                Share = FileShare.None
            };
            if (!OperatingSystem.IsWindows())
            {
                options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            }

            // Erst nach exklusivem Anlegen gehört uns die Datei. / Take ownership only after exclusive creation.
            using (var stream = new FileStream(temporary, options))
            {
                owned = temporary;
                using var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true);
                write(writer);
                writer.Flush();
                stream.Flush(flushToDisk: true);
            }

            // Nach dem Umbenennen ist der Erfolg endgültig. / The rename commits success even if cancelled later.
            operation = "replace";
            token.ThrowIfCancellationRequested();
            File.Move(temporary, target, overwrite: true);
            owned = null;
            return new();
        }
        catch (OperationCanceledException)
        {
            return new("PC_CANCEL", operation: operation);
        }
        catch (Exception error) when (IsFileError(error))
        {
            return new("PC_IO", operation: operation);
        }
        finally
        {
            if (owned is not null)
            {
                try { File.Delete(owned); }
                catch (Exception error) when (IsFileError(error))
                {
                    // Ersten Fehler bewahren. / Preserve the original failure.
                }
            }
        }
    }

    private static void Write(BinaryWriter writer, PCodeDocument document, CancellationToken token)
    {
        writer.Write("TPL0"u8);
        writer.Write(document.Version);
        writer.Write((byte)document.Model);
        writer.Write(document.Instructions.Length);
        writer.Write(document.Constants.Length);
        foreach (var instruction in document.Instructions)
        {
            token.ThrowIfCancellationRequested();
            writer.Write((byte)instruction.Op);
            writer.Write(instruction.Level);
            writer.Write(instruction.Argument);
        }

        // Rohe Bits erhalten auch verschiedene NaN-Werte. / Raw bits preserve distinct NaN values.
        foreach (var value in document.Constants)
        {
            token.ThrowIfCancellationRequested();
            writer.Write((byte)value.Model);
            writer.Write(value.Bits);
        }
    }
}
