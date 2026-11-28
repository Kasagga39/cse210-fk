using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Create a list to hold shapes (polymorphic list)
        List<Shape> shapes = new List<Shape>();

        // Add different kinds of shapes to the same list
        shapes.Add(new Square("Red", 4f));
        shapes.Add(new Rectangle("Blue", 5f, 3f));
        shapes.Add(new Circle("Green", 2f));

        // Add a few more to demonstrate polymorphism further
        shapes.Add(new Square("Yellow", 2.5f));
        shapes.Add(new Rectangle("Purple", 7f, 2f));
        shapes.Add(new Circle("Orange", 1.5f));

        // Iterate through the list and display color and area
        Console.WriteLine("Shape Areas:");
        Console.WriteLine("------------");
        foreach (Shape shape in shapes)
        {
            // The same line of code calls different GetArea() methods
            // depending on the actual runtime type of the object.
            Console.WriteLine($"Color: {shape.GetColor(),-8} Area: {shape.GetArea():F2}");
        }
    }
}