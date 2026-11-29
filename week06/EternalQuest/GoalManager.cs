using System;
using System.Collections.Generic;
using System.IO;

// Manages the list of goals, score, leveling, and save/load operations.
public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void AddGoal(Goal goal) => _goals.Add(goal);
    public List<Goal> GetGoals() => _goals;
    public int GetScore() => _score;
    public int GetLevel() => _score / 1000 + 1;

    public string GetLevelTitle()
    {
        int level = GetLevel();
        if (level >= 20) return "Celestial Legend";
        if (level >= 15) return "Exalted Disciple";
        if (level >= 10) return "Faithful Steward";
        if (level >= 5) return "Diligent Servant";
        return "Seeker";
    }

    // Polymorphic dispatch — calls the correct override for each goal type.
    public void RecordGoal(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[index];

        if (goal is NegativeGoal)
        {
            _score -= goal.GetPoints();
            Console.WriteLine($"Ouch! You lost {goal.GetPoints()} points. Score: {_score}");
            return;
        }

        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete!");
            return;
        }

        goal.RecordEvent();
        _score += goal.GetPoints();
        Console.WriteLine($"+{goal.GetPoints()} points! Total score: {_score}");

        if (goal is ChecklistGoal checklist && checklist.JustEarnedBonus())
        {
            _score += checklist.GetBonus();
            Console.WriteLine($"BONUS! +{checklist.GetBonus()} points for completing the checklist!");
        }

        Console.WriteLine($"Level {GetLevel()} ({GetLevelTitle()})");
    }

    public void DisplayScore()
    {
        Console.WriteLine($"\n⭐ Score: {_score} points | Level {GetLevel()} ({GetLevelTitle()})\n");
    }

    public void DisplayGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }

        Console.WriteLine("\nYour Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
        Console.WriteLine();
    }

    public void Save(string filename)
    {
        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine($"Score:{_score}");
            foreach (Goal goal in _goals)
                output.WriteLine(goal.GetStringRepresentation());
        }
        Console.WriteLine($"Saved to {filename}.");
    }

    public void Load(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = 0;

        foreach (string line in lines)
        {
            string[] typeSplit = line.Split(':');
            if (typeSplit.Length < 2) continue;

            string type = typeSplit[0];
            string[] parts = typeSplit[1].Split(',');

            switch (type)
            {
                case "Score":
                    _score = int.Parse(parts[0]);
                    break;
                case "SimpleGoal":
                    _goals.Add(new SimpleGoal(parts[0], parts[1],
                        int.Parse(parts[2]), bool.Parse(parts[3])));
                    break;
                case "EternalGoal":
                    _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                    break;
                case "ChecklistGoal":
                    _goals.Add(new ChecklistGoal(parts[0], parts[1],
                        int.Parse(parts[2]), int.Parse(parts[3]),
                        int.Parse(parts[4]), int.Parse(parts[5])));
                    break;
                case "NegativeGoal":
                    _goals.Add(new NegativeGoal(parts[0], parts[1], int.Parse(parts[2])));
                    break;
                case "ProgressGoal":
                    _goals.Add(new ProgressGoal(parts[0], parts[1],
                        int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4])));
                    break;
            }
        }
        Console.WriteLine($"Loaded from {filename}.");
    }
}