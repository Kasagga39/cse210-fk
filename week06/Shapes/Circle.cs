using System;

public class Circle : Shape
{
    // Radius of the circle
    private float _radius;

    // Constructor: accepts color and radius, passes color to base
    public Circle(string color, float radius) : base(color)
    {
        _radius = radius;
    }

    // Override GetArea to return π * r²
    public override float GetArea()
    {
        return (float)(Math.PI * _radius * _radius);
    }
}