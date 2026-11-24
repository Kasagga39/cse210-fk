using System;
using System.Threading;

namespace MindfulnessProgram
{
    public class BreathingActivity : Activity
    {
        public BreathingActivity() : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
        { }

        public override void Run()
        {
            DisplayStartingMessage();
            DateTime endTime = DateTime.Now.AddSeconds(_duration);
            bool breatheIn = true;

            while (DateTime.Now < endTime)
            {
                if (breatheIn)
                {
                    Console.Write("Breathe in... ");
                    ShowGrowingBar(3);
                }
                else
                {
                    Console.Write("Breathe out... ");
                    ShowCountdown(3);
                }
                breatheIn = !breatheIn;
                Console.WriteLine();
            }
            DisplayEndingMessage();
        }

        /// <summary>
        /// Exceeding requirement: growing/shrinking bar animation for breathing.
        /// </summary>
        private void ShowGrowingBar(int seconds)
        {
            int totalSteps = 30;
            for (int i = 0; i <= totalSteps; i++)
            {
                double t = (double)i / totalSteps;
                double eased = 1 - Math.Pow(1 - t, 2);
                int barLength = (int)(eased * 20);
                Console.Write("\rBreathe in... " + new string('█', barLength) + new string('░', 20 - barLength));
                Thread.Sleep(seconds * 1000 / totalSteps);
            }
            Console.Write("\r" + new string(' ', Console.WindowWidth - 1) + "\r");
        }
    }
}