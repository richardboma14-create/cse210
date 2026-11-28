using System;

class Program
{
    static void Main(string[] args)
    {
        ActivityLog log = new ActivityLog();

        bool running = true;

        Console.WriteLine("==================================");
        Console.WriteLine("     MINDFULNESS PROGRAM");
        Console.WriteLine("==================================");
        Console.WriteLine("Take a moment. Relax. Be present.");
        Console.WriteLine();

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Please select an activity:");
            Console.WriteLine();
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. View Activity History");
            Console.WriteLine("5. Exit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    log.RecordActivity(breathing);
                    break;

                case "2":
                    ReflectingActivity reflection = new ReflectingActivity();
                    reflection.Run();
                    log.RecordActivity(reflection);
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    log.RecordActivity(listing);
                    break;

                case "4":
                    log.DisplayHistory();
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "5":
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    Console.WriteLine("Take care of yourself. Goodbye!");
                    running = false;
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Invalid choice. Please select a number from 1 to 5.");
                    break;
            }
        }

        // CREATIVITY AND EXCEEDING REQUIREMENTS:
        // 1. Added a permanent activity log using file handling.
        // 2. Added activity history with completion statistics.
        // 3. Added total mindfulness time tracking.
        // 4. Used random prompts and questions without repetition
        //    within the reflection activity session.
        // 5. Added input validation for activity duration and menu choices.
        // 6. Added reusable spinner and countdown animations.
    }
}
