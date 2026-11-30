using System;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected DateTime Date => _date;
    protected int Minutes => _minutes;

    // Abstract methods — must be overridden in derived classes (Rubric #4)
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    // Defined once in the base class, calls the virtual methods (Rubric #5)
    public virtual string GetSummary()
    {
        string dateString = _date.ToString("dd MMM yyyy");
        string activityName = GetType().Name;
        return $"{dateString} {activityName} ({_minutes} min)- " +
               $"Distance {GetDistance():F1} miles, " +
               $"Speed {GetSpeed():F1} mph, " +
               $"Pace: {GetPace():F1} min per mile";
    }
}