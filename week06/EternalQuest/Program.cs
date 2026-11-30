using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== ETERNAL QUEST =====");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Display quest summary");
            Console.WriteLine("5. Save goals");
            Console.WriteLine("6. Load goals");
            Console.WriteLine("7. Quit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    RecordGoalEvent(manager);
                    break;

                case "4":
                    DisplayQuestSummary(manager);
                    break;

                case "5":
                    manager.SaveGoals("goals.txt");
                    break;

                case "6":
                    manager.LoadGoals("goals.txt");
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thanks for playing Eternal Quest. Keep progressing!");
                    break;

                default:
                    Console.WriteLine("Invalid selection. Please try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select goal type: ");
        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        int points = GetNumber("Enter points for this goal: ", 0);

        if (type == "1")
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            manager.AddGoal(goal);
        }
        else if (type == "2")
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            manager.AddGoal(goal);
        }
        else if (type == "3")
        {
            int target = GetNumber("How many times must this goal be completed? ", 1);
            int bonus = GetNumber("Enter completion bonus points: ", 0);

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus
            );

            manager.AddGoal(goal);
        }
        else
        {
            Console.WriteLine("Invalid goal type. No goal was created.");
            return;
        }

        Console.WriteLine("Your new goal has been created successfully!");
    }

    static void RecordGoalEvent(GoalManager manager)
    {
        if (manager.GetGoalCount() == 0)
        {
            Console.WriteLine("You have no goals to record yet.");
            return;
        }

        manager.DisplayGoals();

        int selection = GetNumber(
            "Which goal did you accomplish? Enter its number: ", 1
        );

        int previousScore = manager.GetScore();

        manager.RecordEvent(selection - 1);

        int newScore = manager.GetScore();

        if (newScore > previousScore)
        {
            CheckAchievements(previousScore, newScore);
        }
    }

    static void DisplayQuestSummary(GoalManager manager)
    {
        int score = manager.GetScore();
        int level = (score / 1000) + 1;

        int totalGoals = manager.GetGoalCount();
        int completedGoals = manager.GetCompletedGoalCount();
        int ongoingGoals = totalGoals - completedGoals;

        Console.WriteLine("\n===== QUEST SUMMARY =====");
        Console.WriteLine($"Total Points: {score}");
        Console.WriteLine($"Current Level: {level}");
        Console.WriteLine($"Total Goals: {totalGoals}");
        Console.WriteLine($"Completed Goals: {completedGoals}");
        Console.WriteLine($"Ongoing Goals: {ongoingGoals}");

        Console.WriteLine($"Points until next level: {1000 - (score % 1000)}");

        Console.WriteLine("\nKeep going! Every good effort counts.");
    }

    static void CheckAchievements(int previousScore, int newScore)
    {
        // CREATIVE ENHANCEMENTS:
        // 1. A leveling system rewards every 1,000 points.
        // 2. Achievement messages celebrate important point milestones.
        // 3. The quest summary displays completed and ongoing goals.

        int[] milestones = { 500, 1000, 2500, 5000 };

        foreach (int milestone in milestones)
        {
            if (previousScore < milestone && newScore >= milestone)
            {
                Console.WriteLine("\n*** ACHIEVEMENT UNLOCKED! ***");

                switch (milestone)
                {
                    case 500:
                        Console.WriteLine("Rising Adventurer: You earned 500 points!");
                        break;

                    case 1000:
                        Console.WriteLine("Quest Level 2: You've reached 1,000 points!");
                        break;

                    case 2500:
                        Console.WriteLine("Dedicated Disciple: 2,500 points achieved!");
                        break;

                    case 5000:
                        Console.WriteLine("Eternal Champion: You've earned 5,000 points!");
                        break;
                }
            }
        }

        int oldLevel = (previousScore / 1000) + 1;
        int newLevel = (newScore / 1000) + 1;

        if (newLevel > oldLevel)
        {
            Console.WriteLine($"\nLEVEL UP! You are now Level {newLevel}!");
        }
    }

    static int GetNumber(string prompt, int minimum)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out number) && number >= minimum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a valid number (at least {minimum}).");
        }
    }
}
