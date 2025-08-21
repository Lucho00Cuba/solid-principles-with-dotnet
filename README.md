# SOLID Principles in .NET

This repository demonstrates the five **SOLID principles** of object-oriented design using **C#** and **.NET**.
Each principle includes a brief definition, a **bad example** (intentionally violating the principle), and a **good example** (compliant design).
All examples are implemented in separate projects with simple console demos.

---

## Repository Structure

```
SolidPrinciples.SRP/            # Single Responsibility Principle (bad vs. good)
SolidPrinciples.OCP/            # Open/Closed Principle (bad vs. good)
SolidPrinciples.LSP/            # Liskov Substitution Principle (bad vs. good)
SolidPrinciples.ISP/            # Interface Segregation Principle (bad vs. good)
SolidPrinciples.DIP/            # Dependency Inversion Principle (bad vs. good)
```

Each project prints two blocks to the console:
- **Without &lt;principle&gt;** → non‑compliant version to expose the smell.
- **With &lt;principle&gt;** → refactored version following the principle.

---

## 1) Single Responsibility Principle (SRP)

**Definition:** A class should have only one reason to change — i.e., exactly one responsibility.

**Project:** `SolidPrinciples.SRP`

- ❌ **Without SRP**
  - `BeerManager` — mixes responsibilities: **stores data**, **formats report lines**, and **writes files**.
    - Methods: `AddBeer`, `GetAll`, `GenerateReportLines`, `SaveReportToFile`.

- ✅ **With SRP**
  - `BeerInventory` — **stores data only** (`AddBeer`, `GetAll`).
  - `BeerReportGenerator` — **formats** report lines from an inventory (`GenerateReportLines`).
  - `ReportFileWriter` — **persists** report lines to disk (`SaveToFile`).

**Demo output highlights:**
- The good version prints the same information but each class has a single responsibility.

---

## 2) Open/Closed Principle (OCP)

**Definition:** Software entities should be **open for extension** but **closed for modification**.

**Project:** `SolidPrinciples.OCP`

- ❌ **Without OCP**
  - `HardcodedDiscountCalculator` — applies discounts with **inlined, hard‑coded rules**.
    - Data model: `FlaggedCart` with `FlaggedCartItem` and a `DiscountFlag` enum.
    - Any new discount requires **editing** the calculator (violates OCP).

- ✅ **With OCP**
  - Abstraction: `IDiscountRule` with `IsMatch(ShoppingCart, CartLine)` and `GetDiscount(...)`.
  - Data model: `ShoppingCart` with immutable `CartLine`.
  - Rules (extensions):
    - `BeerBulkDiscountRule` — 10% for `BEER-` SKUs when `Quantity ≥ 3`.
    - `CartVolumeDiscountRule` — flat `5.00` per cart (evenly distributed) when total units `≥ 5`.
    - `SeasonalPercentDiscountRule` — 15% when the provided predicate is active.
  - Orchestrator: `PriceCalculator` — **closed for modification**, you add new rules by creating new classes, not by editing it.

**Demo output highlights:**
- Both bad and good paths now compute the **same total**, proving the refactor preserves behavior while enabling extension.

---

## 3) Liskov Substitution Principle (LSP)

**Definition:** Subtypes must be substitutable for their base types **without changing program correctness**.

**Project:** `SolidPrinciples.LSP`

- ❌ **Without LSP**
  - `Square : Rectangle` overrides setters to keep sides equal. Code that expects **independent** `Width`/`Height` fails when receiving a `Square` as a `Rectangle`.
  - Helper: `GeometryNonCompliant.SetAndGetArea` assumes independent setters → substitution fails.

- ✅ **With LSP**
  - Stable abstraction: `IShapeWithArea`.
  - Shapes:
    - `RectangleShape` — immutable width/height.
    - `SquareShape` — immutable side.
  - Helper: `GeometryCompliant.TotalArea(IEnumerable<IShapeWithArea>)` treats all shapes uniformly.

**Demo output highlights:**
- The bad demo shows an **unexpected area** when substituting `Square` for `Rectangle`.
- The good demo aggregates areas via the interface without surprises.

---

## 4) Interface Segregation Principle (ISP)

**Definition:** Clients should not be forced to depend on interfaces they **do not use**.

**Project:** `SolidPrinciples.ISP`

- ❌ **Without ISP**
  - Fat interface: `IOfficeMachine` (Print, Scan, Fax).
  - `SimplePrinter : IOfficeMachine` — implements methods it cannot support and throws `NotSupportedException`.
  - Client: `NonIspReportService` depends on the **fat** interface even though it only needs printing.

- ✅ **With ISP**
  - Segregated interfaces: `IPrinter`, `IScanner`, `IFax`.
  - Devices: `BasicPrinter`, `NetworkScanner`, `MultiFunctionDevice` (implements all three where it makes sense).
  - Client: `ReportService` depends **only** on the capabilities it needs.

**Demo output highlights:**
- The bad demo shows controlled runtime errors for unsupported members.
- The good demo composes capabilities explicitly.

---

## 5) Dependency Inversion Principle (DIP)

**Definition:** High‑level modules should not depend on low‑level modules; **both** should depend on **abstractions**.

**Project:** `SolidPrinciples.DIP`

- ❌ **Without DIP**
  - `TightlyCoupledInvoiceService` directly creates and uses concretes: `FileInvoiceRepositoryHardcoded` and `ConsoleNotifierHardcoded`.
  - Any change in storage/notification forces editing the **high‑level** service.

- ✅ **With DIP**
  - Abstractions: `IInvoiceRepository`, `INotifier`.
  - Implementations: `FileInvoiceRepository`, `ConsoleNotifier`, `CompositeNotifier`.
  - High‑level: `InvoiceService` depends on **interfaces**; wiring happens in the composition root (Program).

**Demo output highlights:**
- Swap repository/notifier implementations without touching `InvoiceService`.

---

## Requirements

- **.NET SDK 8.0 or later**
  - Verify with `dotnet --info` (look for `Version: 8.x` or higher).
- **Git** to clone/fetch the repository.
- **Operating System:** Windows, macOS, or Linux.
- **Permissions:** Write access in the working directory (the demos create small files like `beer_report_*.txt` and `invoices*.csv`).
- **Optional (recommended):**
  - **Visual Studio Code** with the **C# Dev Kit** extension (`ms-dotnettools.csdevkit`).
  - EditorConfig support (the repo includes `.editorconfig`).

## How to Run the Examples

You can run each project from the solution root with `dotnet run`:

```bash
# SRP
dotnet run --project SolidPrinciples.SRP

# OCP
dotnet run --project SolidPrinciples.OCP

# LSP
dotnet run --project SolidPrinciples.LSP

# ISP
dotnet run --project SolidPrinciples.ISP

# DIP
dotnet run --project SolidPrinciples.DIP
```

Each run prints first the **Without** (non‑compliant) demo and then the **With** (compliant) demo.

---

## Conventions Used

- **Naming:** bad paths use terms like `Hardcoded`, `TightlyCoupled`, `Flagged`, or explicit comments noting the violation; good paths use `*Shape`, `*Inventory`, `*ReportGenerator`, `*FileWriter`, etc.
- **Documentation:** XML docs are included for public APIs and key implementation details to clarify responsibilities.
- **Immutability where helpful:** read‑only records (`CartLine`) and copies/snapshots avoid leaking internal state.

---

## License

This project is licensed under the MIT License. See the [LICENSE](./LICENSE) file for more details.
