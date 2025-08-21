// Solid Principles - Single Responsibility Principle (SRP) Example
// SRP: A class should have only one reason to change, meaning it should only have one job or responsibility.

// Main
WithoutSrp();
Console.WriteLine("\n++++++++++++++\n");
WithSrp();
return;

void WithoutSrp() {
    Console.WriteLine("Starting without SRP:");

    var beerManager = new BeerManager();
    beerManager.AddBeer("IPA");
    beerManager.AddBeer("Stout");

    foreach (var beerName in beerManager.GetAll()) {
        Console.WriteLine($"Beer: {beerName}");
    }

    foreach (var reportLine in beerManager.GenerateReportLines()) {
        Console.WriteLine($"Report: {reportLine}");
    }

    beerManager.SaveReportToFile("beer_report_without_srp.txt");

    Console.WriteLine("End without SRP");
}

void WithSrp() {
    Console.WriteLine("Starting with SRP:");

    var inventory = new BeerInventory();
    inventory.AddBeer("IPA");
    inventory.AddBeer("Stout");

    foreach (var beerName in inventory.GetAll()) {
        Console.WriteLine($"Beer: {beerName}");
    }

    var reportGenerator = new BeerReportGenerator(inventory);
    foreach (var reportLine in reportGenerator.GenerateReportLines()) {
        Console.WriteLine($"Report: {reportLine}");
    }
    var reportWriter = new ReportFileWriter();
    var reportLines = reportGenerator.GenerateReportLines();
    reportWriter.SaveToFile("beer_report_with_srp.txt", reportLines);

    Console.WriteLine("End with SRP");
}

// ====================
// ==== WITHOUT SRP ===
// ====================

/// <summary>
/// Demonstration of an SRP violation: stores beer names, builds report lines, and writes files in a single class.
/// </summary>
public class BeerManager {
    private List<string> _beerNames = new List<string>();

    /// <summary>
    /// Adds a beer name to the collection.
    /// </summary>
    /// <param name="beerName">Beer name to add to the in‑memory collection.</param>
    public void AddBeer(string beerName) => this._beerNames.Add(beerName);

    /// <summary>
    /// Returns all beer names currently stored in memory.
    /// </summary>
    /// <returns>A list containing the stored beer names.</returns>
    public List<string> GetAll() => this._beerNames;


    /// <summary>
    /// Builds formatted report lines from the current collection (e.g., "Beer: IPA").
    /// </summary>
    /// <returns>A list of human‑readable lines for reporting.</returns>
    public List<string> GenerateReportLines() {
        var data = new List<string>();
        foreach (var beerName in this._beerNames) {
            data.Add($"Beer: {beerName}");
        }
        return data;
    }

    /// <summary>
    /// Writes the generated report lines to a text file on disk.
    /// </summary>
    /// <param name="filePath">Destination file path (will be created or overwritten).</param>
    /// <remarks>
    /// This I/O concern living here is intentional to illustrate the SRP violation.
    /// </remarks>
    public void SaveReportToFile(string filePath) {
        using var writer = new StreamWriter(filePath);
        foreach (var line in this.GenerateReportLines()) {
            writer.WriteLine(line);
        }
    }
}

// =================
// ==== WITH SRP ===
// =================


/// <summary>
/// SRP‑compliant: holds beer names only (no formatting or persistence).
/// </summary>
public class BeerInventory {
    private List<string> _beerNames = new List<string>();

    /// <summary>
    /// Adds a beer to the collection.
    /// </summary>
    /// <param name="beerName">Beer name to add to the inventory.</param>
    public void AddBeer(string beerName) => this._beerNames.Add(beerName);

    /// <summary>
    /// Returns all beer names currently stored in the inventory.
    /// </summary>
    /// <returns>A list containing the stored beer names.</returns>
    public List<string> GetAll() => this._beerNames;
}

/// <summary>
/// Produces presentation/report lines from a <see cref="BeerInventory"/> (formatting responsibility).
/// </summary>
/// <param name="inventory">Source inventory to read beer names from.</param>
public class BeerReportGenerator(BeerInventory inventory) {

    /// <summary>
    /// Builds formatted report lines from the provided inventory (e.g., "Beer: Stout").
    /// </summary>
    /// <returns>A list of human‑readable lines.</returns>
    public List<string> GenerateReportLines() {
        var data = new List<string>();
        foreach (var beerName in inventory.GetAll()) {
            data.Add($"Beer: {beerName}");
        }
        return data;
    }
}

/// <summary>
/// Writes report lines to persistent storage (file system responsibility).
/// </summary>
public class ReportFileWriter {
    /// <summary>
    /// Saves the given report lines to a text file.
    /// </summary>
    /// <param name="filePath">Destination file path (will be created or overwritten).</param>
    /// <param name="reportLines">Lines to write, one per row.</param>
    public void SaveToFile(string filePath, List<string> reportLines) {
        using var writer = new StreamWriter(filePath);
        foreach (var line in reportLines) {
            writer.WriteLine(line);
        }
    }
}
