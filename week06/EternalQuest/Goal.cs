using System;

// Abstract base class containing all shared attributes and behaviors for goals.
public abstract class Goal
{
    // Protected so derived classes can access directly (Criterion 2)
    protected string _shortName;
    protected string _description;
    protected int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    // Shared accessors (defined once, inherited by all — Criterion 5)
    public string GetShortName() => _shortName;
    public string GetDescription() => _description;
    public int GetPoints() => _points;

    // Abstract methods — each derived class MUST override (Criterion 4)
    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetDetailsString();
    public abstract string GetStringRepresentation();
}