using System;

public class Rectangle : Shape
{
    // Two sides of the rectangle
    private float _length;
    private float _width;

    // Constructor: accepts color, length, and width, passes color to base
    public Rectangle(string color, float length, float width) : base(color)
    {
        _length = length;
        _width = width;
    }

    // Override GetArea to return length * width
    public override float GetArea()
    {
        return _length * _width;
    }
}