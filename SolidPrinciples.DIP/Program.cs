// Solid Principles - Dependency Inversion Principle (DIP) Example
// DIP: High-level modules should not depend on low-level modules. Both should depend on abstractions.

// Main
WithoutDip();
Console.WriteLine("\n++++++++++++++\n");
WithDip();
return;

void WithoutDip() {
    Console.WriteLine("Starting WITHOUT DIP:\n");
    var service = new TightlyCoupledInvoiceService();
    service.Create("Acme Corp", 199.99m);
    Console.WriteLine("\nNote: Changing persistence or notification implies editing TightlyCoupledInvoiceService (violates DIP).\n");
}

void WithDip() {
    Console.WriteLine("Starting WITH DIP:\n");

    // Composition root: choose concrete implementations here (can be swapped without editing InvoiceService)
    IInvoiceRepository repository = new FileInvoiceRepository("invoices.csv");
    INotifier notifier = new CompositeNotifier(new ConsoleNotifier());

    var service = new InvoiceService(repository, notifier);
    service.Create("Globex LLC", 349.50m);

    Console.WriteLine("\nNote: To change storage (e.g., DB/HTTP) or notification (e.g., Email/SMS), add new implementations of the abstractions and wire them here.\n");
}

// Without DIP

/// <summary>
/// Simple invoice record for the demo.
/// </summary>
/// <param name="Id">Invoice identifier.</param>
/// <param name="Customer">Customer name.</param>
/// <param name="Amount">Invoice amount.</param>
public readonly record struct Invoice(string Id, string Customer, decimal Amount);

/// <summary>
/// BAD: Concrete file-based repository used directly by the high-level service (tight coupling).
/// </summary>
public sealed class FileInvoiceRepositoryHardcoded(string filePath) {
    /// <summary>Persists the invoice to a CSV file.</summary>
    /// <param name="invoice">Invoice to persist.</param>
    public void Save(Invoice invoice) {
        var line = $"{invoice.Id};{invoice.Customer};{invoice.Amount}";
        File.AppendAllLines(filePath, [line]);
    }
}

/// <summary>
/// BAD: Concrete notifier used directly by the high-level service (tight coupling).
/// </summary>
public sealed class ConsoleNotifierHardcoded {
    public void Notify(string message) => Console.WriteLine($"[NOTIFY] {message}");
}

/// <summary>
/// BAD: High-level service tightly coupled to concrete details (violates DIP).
/// </summary>
public sealed class TightlyCoupledInvoiceService {
    private readonly FileInvoiceRepositoryHardcoded _repository = new("invoices_bad.csv");
    private readonly ConsoleNotifierHardcoded _notifier = new();

    /// <summary>Creates and stores an invoice, then notifies the operation using concrete dependencies.</summary>
    /// <param name="customer">Customer name.</param>
    /// <param name="amount">Invoice amount.</param>
    public void Create(string customer, decimal amount) {
        var invoice = new Invoice(Guid.NewGuid().ToString(), customer, amount);
        this._repository.Save(invoice);                         // concrete dependency
        this._notifier.Notify($"Saved invoice {invoice.Id} for {customer} -> {amount:C}"); // concrete dependency
    }
}


// With DIP

/// <summary>
/// Abstraction for invoice persistence.
/// </summary>
public interface IInvoiceRepository {
    /// <summary>Persists the specified invoice.</summary>
    /// <param name="invoice">Invoice to persist.</param>
    void Save(Invoice invoice);
}
/// <summary>
/// Abstraction for notifications.
/// </summary>
public interface INotifier {
    /// <summary>Sends a notification message.</summary>
    /// <param name="message">Message to send.</param>
    void Notify(string message);
}

/// <summary>
/// High-level service that depends on abstractions; concrete details are composed externally (DIP-compliant).
/// </summary>
/// <param name="repo">Repository abstraction used to persist invoices.</param>
/// <param name="notifier">Notifier abstraction used to communicate events.</param>
public sealed class InvoiceService(IInvoiceRepository repo, INotifier notifier) {

    /// <summary>Creates an invoice, persists it via the repository, and notifies via the notifier.</summary>
    /// <param name="customer">Customer name.</param>
    /// <param name="amount">Invoice amount.</param>
    public void Create(string customer, decimal amount) {
        var invoice = new Invoice(Guid.NewGuid().ToString(), customer, amount);
        repo.Save(invoice);
        notifier.Notify($"Saved invoice {invoice.Id} for {customer} -> {amount:C}");
    }
}

/// <summary>
/// File-based repository implementing the persistence abstraction.
/// </summary>
public sealed class FileInvoiceRepository(string filePath) : IInvoiceRepository {

    /// <inheritdoc />
    public void Save(Invoice invoice) {
        var line = $"{invoice.Id};{invoice.Customer};{invoice.Amount}";
        File.AppendAllLines(filePath, [line]);
    }
}

/// <summary>
/// Console-based notifier implementing the abstraction.
/// </summary>
public sealed class ConsoleNotifier : INotifier {
    /// <inheritdoc />
    public void Notify(string message) => Console.WriteLine($"[NOTIFY] {message}");
}

/// <summary>
/// Composite notifier example to show easy extension without changing the service.
/// </summary>
/// <param name="notifiers">The notifiers to fan-out notifications to.</param>
public sealed class CompositeNotifier(params INotifier[] notifiers) : INotifier {
    private readonly IReadOnlyList<INotifier> _notifiers = notifiers;

    /// <inheritdoc />
    public void Notify(string message) {
        foreach (var n in this._notifiers) n.Notify(message);
    }
}
