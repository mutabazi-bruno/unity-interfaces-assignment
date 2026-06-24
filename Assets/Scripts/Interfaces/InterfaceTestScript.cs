using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// IShape defines the methods every shape must have.
// Only shared behaviour goes here CalculateArea and CalculatePerimeter
// apply to all shapes, so those are the interface's contract.
public interface IShape
{
    float CalculateArea();
    float CalculatePerimeter();
}

// Trapezium implements IShape plus its own unique method
// for working out the unknown sides using the Pythagorean theorem.

public class Trapezium : IShape
{
    private float parallelSideA = 10f;
    private float parallelSideB = 6f;
    private float height = 4f;
    private float leg1 = 5f;
    private float leg2 = 5f;

    public float CalculateArea()
    {
        // Area of a trapezium = 0.5 * (a + b) * h

        return 0.5f * (parallelSideA + parallelSideB) * height;
    }

    public float CalculatePerimeter()
    {
        // Perimeter = sum of all four sides

        return parallelSideA + parallelSideB + leg1 + leg2;
    }

    // Finds the slant leg length using the height and horizontal offset

    public float CalculateUnknownSides()
    {
        float offset = (parallelSideA - parallelSideB) / 2f;
        return Mathf.Sqrt((offset * offset) + (height * height));
    }
}

// Circle implements IShape and adds a method to calculate
// its radius from a known circumference.

public class Circle : IShape
{
    private float radius = 7f;

    public float CalculateArea()
    {
        // Area = π * r²

        return Mathf.PI * radius * radius;
    }

    public float CalculatePerimeter()
    {
        // Circumference = 2 * π * r

        return 2f * Mathf.PI * radius;
    }

    // Derives the radius if you only know the circumference

    public float CalculateRadius(float circumference)
    {
        return circumference / (2f * Mathf.PI);
    }
}

// Nonagon implements IShape and tracks the number of sides,
// which is always 9 for a nonagon.
public class Nonagon : IShape
{
    private float sideLength = 5f;
    private int numberOfSides = 9;

    public float CalculateArea()
    {
        // Area of a regular nonagon = (9/4) * s² * cot(π/9)

        float cotValue = Mathf.Cos(Mathf.PI / 9f) / Mathf.Sin(Mathf.PI / 9f);
        return (9f / 4f) * sideLength * sideLength * cotValue;
    }

    public float CalculatePerimeter()
    {
        // perimeter = number of sides * side length

        return numberOfSides * sideLength;
    }

    public int CalculateNumberOfSides()
    {
        return numberOfSides;
    }
}

// So the interfaceTestScript is attached to a GameObject in the scene.
// Start() creates one instance of each shape, calls all their methods,
// and prints the results to the Unity Console.
public class InterfaceTestScript : MonoBehaviour
{
    void Start()
    {
        // Trapezium 
        
        Trapezium trapezium = new Trapezium();
        Debug.Log("=== Trapezium ===");
        Debug.Log("Area: " + trapezium.CalculateArea());
        Debug.Log("Perimeter: " + trapezium.CalculatePerimeter());
        Debug.Log("Unknown slant side: " + trapezium.CalculateUnknownSides());

        //  Circle 

        Circle circle = new Circle();
        Debug.Log("=== Circle ===");
        Debug.Log("Area: " + circle.CalculateArea());
        Debug.Log("Perimeter (Circumference): " + circle.CalculatePerimeter());
        Debug.Log("Radius from circumference of 43.98: " + circle.CalculateRadius(43.98f));

        //  Nonagon 

        Nonagon nonagon = new Nonagon();
        Debug.Log("=== Nonagon ===");
        Debug.Log("Area: " + nonagon.CalculateArea());
        Debug.Log("Perimeter: " + nonagon.CalculatePerimeter());
        Debug.Log("Number of sides: " + nonagon.CalculateNumberOfSides());
    }

    void Update()
    {

    }
}