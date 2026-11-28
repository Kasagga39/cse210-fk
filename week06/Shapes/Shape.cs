using System;

public class Shape
{
    // Color of the paper
    private string _color;

    // Constructor that accepts the color and sets it
    public Shape(string color)
    {
        _color = color;
    }

    // Getter for color
    public string GetColor()
    {
        return _color;
    }

    // Setter for color
    public void SetColor(string color)
    {
        _color = color;
    }

    // Virtual method for area — to be overridden by derived classes
    public virtual float GetArea()
    {
        return 0f;
    }
}