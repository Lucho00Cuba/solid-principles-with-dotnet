// Solid Principles - Open/Closed Principle (OCP) Example
// OCP: Software entities should be open for extension, but closed for modification.

// Main
WithoutOcp();
Console.WriteLine("\n++++++++++++++\n");
WithOcp();
return;

void WithoutOcp() {
    Console.WriteLine("Starting WITHOUT OCP:\n");
    var cart = new FlaggedCart();
    cart.AddItem("BEER-IPA", 3, 4.50m, DiscountFlag.BeerBulk);
    cart.AddItem("SNACK-CHIPS", 2, 2.00m, DiscountFlag.CartVolume);

    var calculator = new HardcodedDiscountCalculator(seasonalActive: false);
    var total = calculator.Calculate(cart);

    Console.WriteLine($"Items: {string.Join(", ", cart.Items.Select(l => $"{l.Sku} x{l.Quantity}@{l.UnitPrice:C} [{l.DiscountFlag}]"))}");
    Console.WriteLine($"Total (bad): {total:C}");
    Console.WriteLine("\nNote: Adding a new discount requires editing HardcodedDiscountCalculator (violates OCP).\n");
}

void WithOcp() {
    Console.WriteLine("Starting WITH OCP:\n");
    var cart = new ShoppingCart();
    cart.AddItem("BEER-IPA", 3, 4.50m);  // applies BeerBulkDiscountRule
    cart.AddItem("SNACK-CHIPS", 2, 2.00m);

    var rules = new IDiscountRule[] {
        new BeerBulkDiscountRule(),
        new CartVolumeDiscountRule(),
        new SeasonalPercentDiscountRule(() => false) // toggle to true to activate seasonal discount
    };

    var calc = new PriceCalculator(rules);
    var total = calc.Calculate(cart);

    Console.WriteLine($"Items: {string.Join(", ", cart.Items.Select(line => $"{line.Sku} x{line.Quantity}@{line.UnitPrice:C}"))}");
    Console.WriteLine($"Total (good): {total:C}");
    Console.WriteLine("\nNote: Add a new rule type by creating a new class implementing IDiscountRule. No changes in PriceCalculator.\n");
}

// Without OCP

/// <summary>
/// Flags used by the bad example to drive discount behavior.
/// Coupling the calculator to these concrete cases violates OCP.
/// </summary>
public enum DiscountFlag { None, BeerBulk, CartVolume, Seasonal }

/// <summary>
/// Cart line used in the bad example; it embeds a <see cref="DiscountFlag"/> that
/// the hard‑coded calculator switches on.
/// </summary>
/// <param name="Sku">Stock Keeping Unit identifier.</param>
/// <param name="Quantity">Units for this SKU.</param>
/// <param name="UnitPrice">Price per unit.</param>
/// <param name="DiscountFlag">Intended discount category for this line.</param>
public readonly record struct FlaggedCartItem(string Sku, int Quantity, decimal UnitPrice, DiscountFlag DiscountFlag);

/// <summary>
/// Bad example cart: stores items along with discount flags.
/// </summary>
public sealed class FlaggedCart {
    /// <summary>Backing storage for cart lines.</summary>
    private readonly List<FlaggedCartItem> _items = new();

    /// <summary>Adds a line to the flagged cart.</summary>
    /// <param name="sku">Stock Keeping Unit identifier.</param>
    /// <param name="quantity">Units for this SKU.</param>
    /// <param name="unitPrice">Price per unit.</param>
    /// <param name="discountFlag">Discount category to attach to this line.</param>
    public void AddItem(string sku, int quantity, decimal unitPrice, DiscountFlag discountFlag) =>
        this._items.Add(new FlaggedCartItem(sku, quantity, unitPrice, discountFlag));

    /// <summary>Snapshot of current cart lines.</summary>
    public IReadOnlyList<FlaggedCartItem> Items => [.. this._items];
}

/// <summary>
/// BAD: Calculator with hard‑coded discount checks. Adding a new rule requires
/// modifying this class (closed for modification is broken).
/// </summary>
public sealed class HardcodedDiscountCalculator {

    private readonly bool _seasonalActive;

    /// <param name="seasonalActive">When true, applies the seasonal percentage discount.</param>
    public HardcodedDiscountCalculator(bool seasonalActive) => this._seasonalActive = seasonalActive;

    /// <summary>
    /// Computes a total by applying all matching hard‑coded discounts to each line.
    /// </summary>
    /// <param name="cart">Cart containing flagged lines.</param>
    /// <returns>Grand total with discounts applied, rounded to 2 decimals.</returns>
    public decimal Calculate(FlaggedCart cart) {
        decimal total = 0m;
        foreach (var item in cart.Items) {
            var subtotal = item.UnitPrice * item.Quantity;
            var discount = 0m;

            // BAD approach: hard-coded discount rules; adding a new one requires editing this class.
            if (item.Sku.StartsWith("BEER-", StringComparison.OrdinalIgnoreCase) && item.Quantity >= 3) {
                discount += subtotal * 0.10m; // Beer bulk discount
            }
            if (cart.Items.Sum(i => i.Quantity) >= 5) {
                discount += 5.00m / Math.Max(cart.Items.Count, 1); // Cart volume discount spread across items
            }
            if (this._seasonalActive) {
                discount += subtotal * 0.15m; // Seasonal discount
            }

            total += subtotal - discount;
        }
        return decimal.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}


// With OCP

/// <summary>
/// Immutable cart line used by the good example.
/// </summary>
/// <param name="Sku">Stock Keeping Unit identifier.</param>
/// <param name="Quantity">Units for this SKU.</param>
/// <param name="UnitPrice">Price per unit.</param>
public readonly record struct CartLine(string Sku, int Quantity, decimal UnitPrice);

/// <summary>
/// OCP‑friendly cart: stores items without encoding discount behavior.
/// </summary>
public sealed class ShoppingCart {
    /// <summary>Backing storage for cart lines.</summary>
    private readonly List<CartLine> _items = new();

    /// <summary>Adds a line to the cart.</summary>
    /// <param name="sku">Stock Keeping Unit identifier.</param>
    /// <param name="quantity">Units for this SKU.</param>
    /// <param name="unitPrice">Price per unit.</param>
    public void AddItem(string sku, int quantity, decimal unitPrice) => this._items.Add(new CartLine(sku, quantity, unitPrice));

    /// <summary>Snapshot of current cart lines.</summary>
    public IReadOnlyList<CartLine> Items => this._items.ToArray();
}

/// <summary>
/// Extension point for discount logic. New rules can be introduced without changing consumers.
/// </summary>
public interface IDiscountRule {
    /// <summary>
    /// Indicates whether this rule applies to the specified line within the given cart context.
    /// </summary>
    /// <param name="cart">The cart to evaluate.</param>
    /// <param name="line">The cart line under evaluation.</param>
    /// <returns><c>true</c> if the rule should apply; otherwise <c>false</c>.</returns>
    bool IsMatch(ShoppingCart cart, CartLine line);

    /// <summary>
    /// Computes the discount amount for the given line.
    /// </summary>
    /// <param name="cart">The cart context.</param>
    /// <param name="line">The cart line under evaluation.</param>
    /// <param name="currentSubtotal">Current subtotal for the line (quantity × unit price) before this rule.</param>
    /// <returns>The monetary discount to subtract from the subtotal (≥ 0).</returns>
    decimal GetDiscount(ShoppingCart cart, CartLine line, decimal currentSubtotal);
}

/// <summary>
/// GOOD: Aggregates discount rules and applies them per line.
/// Open for extension via new <see cref="IDiscountRule"/> implementations,
/// closed for modification within this class.
/// </summary>
public sealed class PriceCalculator {

    private readonly List<IDiscountRule> _rules;

    /// <param name="rules">Collection of discount rules to evaluate for each line.</param>
    public PriceCalculator(IEnumerable<IDiscountRule> rules) => this._rules = rules.ToList();

    /// <summary>
    /// Calculates the grand total by applying all matching rules to each cart line.
    /// </summary>
    /// <param name="cart">Cart to evaluate.</param>
    /// <returns>Grand total with discounts applied, rounded to 2 decimals.</returns>
    public decimal Calculate(ShoppingCart cart) {
        decimal total = 0m;
        foreach (var line in cart.Items) {
            var subtotal = line.UnitPrice * line.Quantity;
            decimal discount = 0m;
            foreach (var rule in this._rules) {
                if (rule.IsMatch(cart, line)) {
                    discount += rule.GetDiscount(cart, line, subtotal - discount);
                }
            }
            total += subtotal - discount;
        }
        return decimal.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}

// --- Example rules (extensions) ---

/// <summary>10% discount on SKUs starting with "BEER-" when quantity ≥ 3.</summary>
public sealed class BeerBulkDiscountRule : IDiscountRule {
    /// <inheritdoc />
    public bool IsMatch(ShoppingCart cart, CartLine line) => line.Sku.StartsWith("BEER-", StringComparison.OrdinalIgnoreCase) && line.Quantity >= 3;
    /// <inheritdoc />
    public decimal GetDiscount(ShoppingCart cart, CartLine line, decimal currentSubtotal) => currentSubtotal * 0.10m;
}

/// <summary>Flat 5.00 discount per cart (evenly distributed across lines) when total units in cart ≥ 5.</summary>
public sealed class CartVolumeDiscountRule : IDiscountRule {
    /// <inheritdoc />
    public bool IsMatch(ShoppingCart cart, CartLine line) => cart.Items.Sum(l => l.Quantity) >= 5;
    /// <inheritdoc />
    public decimal GetDiscount(ShoppingCart cart, CartLine line, decimal currentSubtotal) => 5.00m / Math.Max(cart.Items.Count, 1);
}

/// <summary>Applies a seasonal 15% discount when the supplied predicate returns true.</summary>
public sealed class SeasonalPercentDiscountRule : IDiscountRule {

    /// <summary>
    /// Predicate used to determine whether the seasonal discount is currently active.
    /// </summary>
    private readonly Func<bool> _isActive;

    /// <summary>
    /// Initializes a new seasonal percentage discount rule (15% when active).
    /// </summary>
    /// <param name="isActive">A delegate that returns <c>true</c> when the seasonal discount should be applied.</param>
    public SeasonalPercentDiscountRule(Func<bool> isActive) => this._isActive = isActive;
    /// <inheritdoc />
    public bool IsMatch(ShoppingCart cart, CartLine line) => this._isActive();
    /// <inheritdoc />
    public decimal GetDiscount(ShoppingCart cart, CartLine line, decimal currentSubtotal) => currentSubtotal * 0.15m;
}
