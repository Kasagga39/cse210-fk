using System;

// 
// EXCEEDING REQUIREMENTS
// 1. Added a fourth activity: GratitudeActivity.
// 2. PromptManager ensures random prompts/questions are not repeated until all
//    have been used at least once in the current session.
// 

namespace MindfulnessProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            bool quit = false;
            while (!quit)
            {
                Console.Clear();
                Console.WriteLine("Mindfulness Program");
                Console.WriteLine("-------------------");
                Console.WriteLine("1. Breathing Activity");
                Console.WriteLine("2. Reflection Activity");
                Console.WriteLine("3. Listing Activity");
                Console.WriteLine("4. Gratitude Activity (extra)");
                Console.WriteLine("5. Show Activity Log");
                Console.WriteLine("6. Quit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Activity activity = null;

                switch (choice)
                {
                    case "1": activity = new BreathingActivity(); break;
                    case "2": activity = new ReflectionActivity(); break;
                    case "3": activity = new ListingActivity(); break;
                    case "4": activity = new GratitudeActivity(); break;
                    case "5":
                        Activity.ShowLog();
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;
                    case "6": quit = true; break;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }

                if (activity != null)
                {
                    activity.Run();
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("Thank you for using the Mindfulness Program. Goodbye!");
        }
    }
}