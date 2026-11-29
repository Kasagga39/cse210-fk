using System;

// A negative goal: each record DEDUCTS points (e.g., breaking a bad habit).
public class NegativeGoal : Goal
{
    public NegativeGoal(string shortName, string description, int points)
        : base(shortName, description, points) { }

    public override void RecordEvent()
    {
        // No state change — points are deducted by the manager.
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[ ] {_shortName} ({_description}) — BAD HABIT (−{_points} pts each)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName},{_description},{_points}";
    }
}