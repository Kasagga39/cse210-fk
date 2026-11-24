using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace MindfulnessProgram
{
    /// <summary>
    /// Base class containing shared attributes and behaviors for all activities.
    /// Encapsulation: all member variables are private.
    /// Abstraction: only activity-relevant members are defined here.
    /// </summary>
    public abstract class Activity
    {
        private string _name;
        private string _description;
        protected int _duration;

        private static Dictionary<string, int> _activityLog = new Dictionary<string, int>();
        private const string LogFileName = "mindfulness_log.txt";

        static Activity()
        {
            LoadLog();
        }

        public Activity(string name, string description)
        {
            _name = name;
            _description = description;
        }

        public string Name => _name;
        public string Description => _description;

        /// <summary>Standard starting message used by every activity.</summary>
        protected void DisplayStartingMessage()
        {
            Console.Clear();
            Console.WriteLine($"--- {_name} ---");
            Console.WriteLine(_description);
            Console.WriteLine();
            Console.Write("Enter the duration of the activity in seconds: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int duration) && duration > 0)
                _duration = duration;
            else
            {
                Console.WriteLine("Invalid input. Defaulting to 30 seconds.");
                _duration = 30;
            }
            Console.WriteLine();
            Console.WriteLine("Prepare to begin...");
            ShowSpinner(3);
        }

        /// <summary>Standard ending message used by every activity.</summary>
        protected void DisplayEndingMessage()
        {
            Console.WriteLine();
            Console.WriteLine("Good job! You have completed the activity.");
            ShowSpinner(2);
            Console.WriteLine($"You have completed the {_name} activity for {_duration} seconds.");
            ShowSpinner(3);
            LogActivity(_name);
        }

        /// <summary>Spinner animation using backspaces.</summary>
        protected void ShowSpinner(int seconds)
        {
            string[] spinner = { "|", "/", "-", "\\" };
            DateTime endTime = DateTime.Now.AddSeconds(seconds);
            int i = 0;
            while (DateTime.Now < endTime)
            {
                Console.Write(spinner[i % spinner.Length]);
                Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                Thread.Sleep(100);
                i++;
            }
            Console.Write(" ");
        }

        /// <summary>Countdown animation using backspaces.</summary>
        protected void ShowCountdown(int seconds)
        {
            for (int i = seconds; i > 0; i--)
            {
                Console.Write(i);
                Thread.Sleep(1000);
                Console.Write("\b \b");
            }
        }

        /// <summary>Each derived activity implements its own run loop.</summary>
        public abstract void Run();

        // ---------- Logging ----------
        private static void LoadLog()
        {
            if (File.Exists(LogFileName))
            {
                try
                {
                    foreach (string line in File.ReadAllLines(LogFileName))
                    {
                        string[] parts = line.Split(':');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int count))
                            _activityLog[parts[0]] = count;
                    }
                }
                catch { /* ignore */ }
            }
        }

        private static void SaveLog()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(LogFileName))
                {
                    foreach (var kvp in _activityLog)
                        sw.WriteLine($"{kvp.Key}:{kvp.Value}");
                }
            }
            catch { /* ignore */ }
        }

        private static void LogActivity(string activityName)
        {
            if (_activityLog.ContainsKey(activityName))
                _activityLog[activityName]++;
            else
                _activityLog[activityName] = 1;
            SaveLog();
        }

        public static void ShowLog()
        {
            Console.WriteLine("\n--- Activity Log ---");
            if (_activityLog.Count == 0)
                Console.WriteLine("No activities logged yet.");
            else
            {
                foreach (var kvp in _activityLog)
                    Console.WriteLine($"{kvp.Key}: {kvp.Value} time(s)");
            }
            Console.WriteLine("--------------------\n");
        }
    }
}