using System;

// A goal that tracks incremental progress toward a large target.
public class ProgressGoal : Goal
{
    private int _currentProgress;
    private int _targetProgress;

    public ProgressGoal(string shortName, string description, int pointsPerUnit,
                        int targetProgress, int currentProgress = 0)
        : base(shortName, description, pointsPerUnit)
    {
        _targetProgress = targetProgress;
        _currentProgress = currentProgress;
    }

    public override void RecordEvent()
    {
        if (_currentProgress < _targetProgress)
            _currentProgress++;
    }

    public override bool IsComplete() => _currentProgress >= _targetProgress;

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {_shortName} ({_description}) — Progress {_currentProgress}/{_targetProgress}";
    }

    public override string GetStringRepresentation()
    {
        return $"ProgressGoal:{_shortName},{_description},{_points},{_targetProgress},{_currentProgress}";
    }
}