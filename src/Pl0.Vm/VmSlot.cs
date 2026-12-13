namespace Pl0.Vm;

// Jede Zuweisung ersetzt auch Rolle und Typ, damit wiederverwendete Plätze keine alten Typen erben.
// Each assignment replaces role and type so reused slots cannot inherit stale tags.
internal readonly record struct VmSlot(int Integer, bool IsControl = false, double? Transport = null);
