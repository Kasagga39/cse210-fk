using System;

/*
 * 
 *  CREATIVITY 
 * 
 *  1. LEVELING SYSTEM:
 *     Every 1000 points earns a level. Titles progress as:
 *     Seeker → Diligent Servant → Faithful Steward →
 *     Exalted Disciple → Celestial Legend.
 *
 *  2. PROGRESS GOALS:
 *     A goal type that tracks incremental progress toward a large
 *     target (e.g., "Run a marathon — 26 miles, 40 pts/mile").
 *
 *  3. BONUS NOTIFICATIONS:
 *     When a ChecklistGoal reaches its target, the program announces
 *     the bonus and adds the extra points.
 *
 *  4. LEVEL DISPLAY AND SCORES:
 *     Every point update shows current level and title.
 */

public class Program
{
    public static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Display Score");
            Console.WriteLine("  7. Quit");
            Console.Write("Select a choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(manager); break;
                case "2": manager.DisplayGoals(); break;
                case "3":
                    Console.Write("Filename to save: ");
                    manager.Save(Console.ReadLine());
                    break;
                case "4":
                    Console.Write("Filename to load: ");
                    manager.Load(Console.ReadLine());
                    break;
                case "5": RecordEvent(manager); break;
                case "6": manager.DisplayScore(); break;
                case "7": running = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nGoal Types:");
        Console.WriteLine("  1. Simple Goal (complete once)");
        Console.WriteLine("  2. Eternal Goal (repeat forever)");
        Console.WriteLine("  3. Checklist Goal (complete N times + bonus)");
        Console.WriteLine("  4. Negative Goal (lose points for bad habit)");
        Console.WriteLine("  5. Progress Goal (incremental toward a target)");
        Console.Write("Which type? ");
        string type = Console.ReadLine();

        Console.Write("Short name: ");
        string shortName = Console.ReadLine();
        Console.Write("Description: ");
        string description = Console.ReadLine();
        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        switch (type)
        {
            case "1":
                manager.AddGoal(new SimpleGoal(shortName, description, points));
                break;
            case "2":
                manager.AddGoal(new EternalGoal(shortName, description, points));
                break;
            case "3":
                Console.Write("Target completions: ");
                int target = int.Parse(Console.ReadLine());
                Console.Write("Bonus points: ");
                int bonus = int.Parse(Console.ReadLine());
                manager.AddGoal(new ChecklistGoal(shortName, description, points, target, bonus));
                break;
            case "4":
                manager.AddGoal(new NegativeGoal(shortName, description, points));
                break;
            case "5":
                Console.Write("Target progress: ");
                int targetProgress = int.Parse(Console.ReadLine());
                manager.AddGoal(new ProgressGoal(shortName, description, points, targetProgress));
                break;
            default:
                Console.WriteLine("Invalid type.");
                return;
        }
        Console.WriteLine("Goal created!");
    }

    private static void RecordEvent(GoalManager manager)
    {
        manager.DisplayGoals();
        if (manager.GetGoals().Count == 0) return;

        Console.Write("Which goal number did you accomplish? ");
        if (int.TryParse(Console.ReadLine(), out int index))
            manager.RecordGoal(index - 1);
        else
            Console.WriteLine("Invalid number.");
    }
}