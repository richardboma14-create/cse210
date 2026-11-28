using System;
using System.IO;

public class ActivityLog
{
    private string _fileName;

    public ActivityLog()
    {
        _fileName = "mindfulness_log.txt";
    }

    public void RecordActivity(Activity activity)
    {
        string entry =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{activity.GetName()}|{activity.GetActivityDuration()}";

        File.AppendAllText(_fileName, entry + Environment.NewLine);

        Console.WriteLine("\nYour activity has been saved to your history!");
    }

    public void DisplayHistory()
    {
        Console.Clear();
        Console.WriteLine("========== MINDFULNESS HISTORY ==========");
        Console.WriteLine();

        if (!File.Exists(_fileName))
        {
            Console.WriteLine("You haven't completed any activities yet.");
            return;
        }

        string[] entries = File.ReadAllLines(_fileName);

        int totalActivities = 0;
        int totalSeconds = 0;

        foreach (string entry in entries)
        {
            string[] details = entry.Split('|');

            if (details.Length == 3 &&
                int.TryParse(details[2], out int duration))
            {
                Console.WriteLine(
                    $"{details[0]} | {details[1]} | {duration} seconds");

                totalActivities++;
                totalSeconds += duration;
            }
        }

        Console.WriteLine();
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"Activities completed: {totalActivities}");
        Console.WriteLine($"Total mindfulness time: {totalSeconds} seconds");
        Console.WriteLine($"Total mindfulness time: {totalSeconds / 60.0:F1} minutes");
        Console.WriteLine("-----------------------------------------");
    }
}