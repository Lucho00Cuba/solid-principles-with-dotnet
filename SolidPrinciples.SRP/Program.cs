// Solid Principles - Single Responsibility Principle (SRP) Example
// SRP: A class should have only one reason to change, meaning it should only have one job or responsibility.

// Main
using SolidPrinciples.SRP.WithoutSRP;
using SolidPrinciples.SRP.WithSRP;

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



