// Solid Principles - Liskov Substitution (LSP) Example
// LSP: Objects of a superclass should be replaceable with objects of a subclass without affecting correctness.
// This file shows two demos: RunWithoutLspDemo (violates LSP) and RunWithLspDemo (complies with LSP).

// Main
WithoutLsp();
Console.WriteLine("\n++++++++++++++\n");
WithLsp();
return;

void WithoutLsp() {
    Console.WriteLine("Starting without LSP:\n");

    var rectArea = GeometryNonCompliant.SetAndGetArea(new Rectangle(), 5, 10);
    Console.WriteLine($"Rectangle area (expected 50): {rectArea}");

    // Substitution with a Square should be safe per LSP, but it's not.
    Rectangle squareAsRectangle = new Square();
    var squareAreaThroughRect = GeometryNonCompliant.SetAndGetArea(squareAsRectangle, 5, 10);

    Console.WriteLine($"Square-as-Rectangle area (EXPECTED 50, GOT {squareAreaThroughRect}) -> LSP violated");
    Console.WriteLine("\nEnd without LSP");
}

void WithLsp() {
    Console.WriteLine("Starting with LSP:\n");

    // Each type respects the IShapeWithArea contract, no surprises when substituting
    IShapeWithArea rectangle = new RectangleShape(5, 10);   // area = 50
    IShapeWithArea square = new SquareShape(5);             // area = 25

    Console.WriteLine($"Rectangle area: {rectangle.Area()}");
    Console.WriteLine($"Square area: {square.Area()}");

    var total = GeometryCompliant.TotalArea([rectangle, square]);
    Console.WriteLine($"Total area (should be 75): {total}");

    Console.WriteLine("\nEnd with LSP");
}

// Without LSP

/// <summary>
/// Non‑compliant mutable rectangle exposing independent width/height setters.
/// </summary>
public class Rectangle {
    /// <summary>Width in arbitrary units.</summary>
    public virtual int Width { get; set; }
    /// <summary>Height in arbitrary units.</summary>
    public virtual int Height { get; set; }
}

/// <summary>
/// Non‑compliant: overrides setters to keep sides equal; this breaks substitutability (LSP).
/// </summary>
public class Square : Rectangle {
    private int _side;
    public override int Width { get => this._side; set => this._side = value; }
    public override int Height { get => this._side; set => this._side = value; }
}

/// <summary>
/// Helper that assumes width and height setters are independent (violated by Square).
/// </summary>
public static class GeometryNonCompliant {
    /// <summary>Sets dimensions and returns area expecting independent width/height.</summary>
    public static int SetAndGetArea(Rectangle r, int width, int height) {
        r.Width = width;     // Expect width to be width
        r.Height = height;   // Expect only height to change
        return r.Width * r.Height;
    }
}

// With LSP

/// <summary>
/// Stable abstraction for shapes that can expose an area. Avoids sharing state across types.
/// </summary>
public interface IShapeWithArea {
    /// <summary>Computes the area.</summary>
    int Area();
}

/// <summary>
/// Compliant rectangle: immutable dimensions; not related by inheritance to Square.
/// </summary>
public sealed class RectangleShape(int width, int height) : IShapeWithArea {
    private int Width { get; } = width;
    private int Height { get; } = height;
    public int Area() => this.Width * this.Height;
}

/// <summary>
/// Compliant square: independent type implementing the same abstraction.
/// </summary>
public sealed class SquareShape(int side) : IShapeWithArea {
    private int Side { get; } = side;
    public int Area() => this.Side * this.Side;
}

public static class GeometryCompliant {
    /// <summary>Computes areas for a batch of shapes via the stable abstraction.</summary>
    public static int TotalArea(IEnumerable<IShapeWithArea> shapes) {
        var sum = 0;
        foreach (var s in shapes) sum += s.Area();
        return sum;
    }
}
