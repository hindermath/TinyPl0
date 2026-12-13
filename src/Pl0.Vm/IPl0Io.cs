namespace Pl0.Vm;

/// <summary>
/// Ganzzahlige Ein- und Ausgabe für PL/0. / Integer input and output for PL/0.
/// </summary>
public interface IPl0Io
{
    /// <summary>
    /// Liest die nächste Ganzzahl. / Reads the next integer.
    /// </summary>
    /// <returns>Die gelesene Ganzzahl. / The integer read.</returns>
    /// <exception cref="EndOfStreamException">Keine weitere Eingabe. / No more input.</exception>
    /// <exception cref="FormatException">Ungültige Ganzzahl. / Invalid integer.</exception>
    int ReadInt();

    /// <summary>
    /// Gibt eine Ganzzahl aus. / Writes an integer.
    /// </summary>
    /// <param name="value">Auszugebende Zahl. / Number to write.</param>
    void WriteInt(int value);
}
