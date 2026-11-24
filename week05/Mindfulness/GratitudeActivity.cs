using System;

namespace MindfulnessProgram
{
    /// <summary>
    /// Exceeding requirement: an additional activity beyond the three required.
    /// </summary>
    public class GratitudeActivity : Activity
    {
        private static System.Collections.Generic.List<string> _prompts = new System.Collections.Generic.List<string>
        {
            "What are three things you are grateful for today?",
            "Who is someone you are thankful for and why?",
            "What is a small joy you experienced recently?",
            "What is a challenge that taught you something valuable?"
        };

        private PromptManager _promptManager;

        public GratitudeActivity() : base("Gratitude Activity",
            "This activity will help you cultivate gratitude by reflecting on the positive aspects of your life and expressing thanks.")
        {
            _promptManager = new PromptManager(_prompts);
        }

        public override void Run()
        {
            DisplayStartingMessage();

            Console.WriteLine($"\n{_promptManager.GetPrompt()}");
            ShowSpinner(3);

            DateTime endTime = DateTime.Now.AddSeconds(_duration);
            while (DateTime.Now < endTime)
            {
                Console.Write("Take a moment to feel grateful... ");
                ShowSpinner(2);
                Console.WriteLine();
            }
            DisplayEndingMessage();
        }
    }
}