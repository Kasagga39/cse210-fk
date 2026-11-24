using System;
using System.Collections.Generic;
using System.Threading;

namespace MindfulnessProgram
{
    public class ListingActivity : Activity
    {
        private static List<string> _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };

        private PromptManager _promptManager;

        public ListingActivity() : base("Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
        {
            _promptManager = new PromptManager(_prompts);
        }

        public override void Run()
        {
            DisplayStartingMessage();

            Console.WriteLine($"\n{_promptManager.GetPrompt()}");
            Console.WriteLine("You will have a few seconds to think before you start listing.");
            ShowCountdown(5);
            Console.WriteLine("Start listing items (press Enter after each):");

            DateTime endTime = DateTime.Now.AddSeconds(_duration);
            List<string> items = new List<string>();

            while (DateTime.Now < endTime)
            {
                if (Console.KeyAvailable)
                {
                    string item = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(item))
                        items.Add(item);
                }
                else
                {
                    Thread.Sleep(100);
                }
            }
            while (Console.KeyAvailable) Console.ReadKey(true);

            Console.WriteLine($"\nYou listed {items.Count} item(s).");
            DisplayEndingMessage();
        }
    }
}