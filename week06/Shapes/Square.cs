using System;

public class Square : Shape
{
    // Side length of the square
    private float _side;

    // Constructor: accepts color and side, passes color to base
    public Square(string color, float side) : base(color)
    {
        _side = side;
    }

    // Override GetArea to return side * side
    public override float GetArea()
    {
        return _side * _side;
    }
}