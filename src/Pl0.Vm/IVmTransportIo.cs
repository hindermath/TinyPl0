using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Pl0.Tests")]

namespace Pl0.Vm;

// Nur ein ausdrücklich übergebener Testadapter wählt diesen Weg für eine Sitzung.
// Only an explicit test adapter selects this path for one session.
internal interface IVmTransportIo : IPl0Io
{
    double ReadDouble();
    void WriteDouble(double value);
}
