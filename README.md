# Unity Interfaces Assignment — IShape

A Unity C# project demonstrating the use of interfaces by defining a common `IShape` contract and implementing it across three different shape classes.

---

## What This Does

The script defines an `IShape` interface with two methods that every shape must implement: `CalculateArea()` and `CalculatePerimeter()`. Three shape classes — `Trapezium`, `Circle`, and `Nonagon` — each implement the interface using their own real geometric formulas. The `InterfaceTestScript` MonoBehaviour runs in Unity's `Start()` method, creates an instance of each shape, calls all their methods, and prints the results to the Unity Console.

---

## Project Structure

```
Assets/
└── Scripts/
    └── Interfaces/
        └── InterfaceTestScript.cs
```

---

## The Interface

```csharp
public interface IShape
{
    float CalculateArea();
    float CalculatePerimeter();
}
```

Only `CalculateArea` and `CalculatePerimeter` are in the interface because those are the only methods shared across all three shapes. Each class also has its own unique method on top of that.

---

## Shape Classes

### Trapezium
- `CalculateArea()` — uses the formula: `0.5 * (a + b) * h`
- `CalculatePerimeter()` — sum of all four sides
- `CalculateUnknownSides()` — finds the slant leg using Pythagoras

### Circle
- `CalculateArea()` — uses `π * r²`
- `CalculatePerimeter()` — circumference using `2 * π * r`
- `CalculateRadius(float circumference)` — works backwards from a given circumference

### Nonagon
- `CalculateArea()` — uses the regular polygon formula: `(9/4) * s² * cot(π/9)`
- `CalculatePerimeter()` — `9 * side length`
- `CalculateNumberOfSides()` — returns 9

---

## Console Output

```
=== Trapezium ===
Area: 32
Perimeter: 26
Unknown slant side: 4.472136

=== Circle ===
Area: 153.938
Perimeter (Circumference): 43.9823
Radius from circumference of 43.98: 6.999634

=== Nonagon ===
Area: 154.5456
Perimeter: 45
Number of sides: 9
```

---

## How to Run

1. Open the project in Unity 6
2. Open the default scene
3. The `InterfaceTestScript` component is attached to a GameObject called `InterfaceTest` in the Hierarchy
4. Press Play
5. Open the Console window — all output appears immediately on start

---

## Built With

- Unity 6
- C#