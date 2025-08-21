// Solid Principles - Interface Segregation Principle (ISP) Example
// ISP: Clients should not be forced to depend on interfaces they do not use.

// Main
WithoutIsp();
Console.WriteLine("\n++++++++++++++\n");
WithIsp();
return;

void WithoutIsp() {
    Console.WriteLine("Starting without ISP:\n");

    IOfficeMachine officeMachine = new SimplePrinter();
    NonIspReportService.PrintMonthlyReport(officeMachine);

    // The following would throw at runtime if called, showing the risk of fat interfaces:
    try {
        Console.WriteLine(officeMachine.Scan());
    } catch (NotSupportedException ex) {
        Console.WriteLine($"[Err] {ex.Message}");
    }

    try {
        officeMachine.Fax("+34123456789", "Hello");
    } catch (NotSupportedException ex) {
        Console.WriteLine($"[Err] {ex.Message}");
    }

    Console.WriteLine("\nEnd without ISP");
}

void WithIsp() {
    Console.WriteLine("Starting with ISP:\n");

    IPrinter printer = new BasicPrinter();
    ReportService.PrintMonthlyReport(printer);

    IScanner scanner = new NetworkScanner();
    var scannedDocument = ReportService.ArchiveScan(scanner);
    Console.WriteLine($"Scanned -> {scannedDocument}");

    // A multifunction device can be passed where individual capabilities are required.
    var mfd = new MultiFunctionDevice();
    ReportService.PrintMonthlyReport(mfd);
    Console.WriteLine($"Scanned -> {ReportService.ArchiveScan(mfd)}");
    ReportService.SendFax(mfd, "+34123456789", "Contract.pdf");

    Console.WriteLine("\nEnd with ISP");
}

// Without ISP

/// <summary>
/// Fat interface: forces implementers and consumers to depend on Print, Scan and Fax.
/// Violates the Interface Segregation Principle (ISP).
/// </summary>
public interface IOfficeMachine {
    /// <summary>Prints a document.</summary>
    void Print(string document);
    /// <summary>Scans a document and returns a representation.</summary>
    string Scan();
    /// <summary>Faxes a document to a phone number.</summary>
    void Fax(string phoneNumber, string document);
}

/// <summary>
/// Non‑ISP implementation: supports printing but is forced to provide Scan/Fax members,
/// which throw <see cref="NotSupportedException"/> at runtime.
/// </summary>
public sealed class SimplePrinter : IOfficeMachine {
    public void Print(string document) => Console.WriteLine($"[Printer] Printing: {document}");
    public string Scan() => throw new NotSupportedException("Scan is not supported by SimplePrinter");
    public void Fax(string phoneNumber, string document) => throw new NotSupportedException("Fax is not supported by SimplePrinter");
}

/// <summary>
/// Non‑ISP client: depends on the fat interface even though it only needs printing.
/// This illustrates why broad interfaces are harmful for consumers.
/// </summary>
public static class NonIspReportService {
    /// <summary>Prints the monthly report using an office machine.</summary>
    /// <param name="machine">Device that provides printing (and, unnecessarily, other capabilities).</param>
    public static void PrintMonthlyReport(IOfficeMachine machine) {
        // Only printing is required, but the dependency drags Scan + Fax for no reason.
        machine.Print("Monthly Report");
    }
}


// With ISP

/// <summary>Print capability only.</summary>
public interface IPrinter {
    /// <summary>Prints a document.</summary>
    /// <param name="document">Content to print.</param>
    void Print(string document);
}
/// <summary>Scan capability only.</summary>
public interface IScanner {
    /// <summary>Scans a document and returns its representation.</summary>
    /// <returns>A string that represents the scanned document.</returns>
    string Scan();
}
/// <summary>Fax capability only.</summary>
public interface IFax {
    /// <summary>Sends a fax with the provided document.</summary>
    /// <param name="phoneNumber">Destination phone number.</param>
    /// <param name="document">Content to fax.</param>
    void Fax(string phoneNumber, string document);
}

/// <summary>
/// Simple device that only prints. No unused members.
/// </summary>
public sealed class BasicPrinter : IPrinter { public void Print(string document) => Console.WriteLine($"[Printer] Printing: {document}"); }

/// <summary>
/// Network scanner that only scans.
/// </summary>
public sealed class NetworkScanner : IScanner { public string Scan() => "[Scanner] ScannedDocument#123"; }

/// <summary>
/// Multifunction device combines capabilities via interface aggregation.
/// </summary>
public sealed class MultiFunctionDevice : IPrinter, IScanner, IFax {
    public void Print(string document) => Console.WriteLine($"[MFD] Printing: {document}");
    public string Scan() => "[MFD] ScannedDocument#ABC";
    public void Fax(string phoneNumber, string document) => Console.WriteLine($"[MFD] Faxing to {phoneNumber}: {document}");
}

/// <summary>
/// Client service now depends only on the capabilities it truly needs.
/// </summary>
public static class ReportService {
    /// <summary>Prints the monthly report.</summary>
    /// <param name="printer">A device capable of printing.</param>
    public static void PrintMonthlyReport(IPrinter printer) => printer.Print("Monthly Report");

    /// <summary>Scans a document for archival.</summary>
    /// <param name="scanner">A device capable of scanning.</param>
    /// <returns>The scanned document representation.</returns>
    public static string ArchiveScan(IScanner scanner) => scanner.Scan();

    /// <summary>Sends a fax with the specified document.</summary>
    /// <param name="fax">A device capable of sending faxes.</param>
    /// <param name="number">Destination phone number.</param>
    /// <param name="doc">Document to send.</param>
    public static void SendFax(IFax fax, string number, string doc) => fax.Fax(number, doc);
}
