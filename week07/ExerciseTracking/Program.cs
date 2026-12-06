using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        Console.WriteLine("This is the ExerciseTracking Project.");

        activities.Add(new Running("02 Dec 2026", 10, 3.0));
        activities.Add(new Running("03 Dec 2026", 20, 10.0));

        activities.Add(new StationaryBiking("02 Dec 2026", 30, 2));
        activities.Add(new StationaryBiking("03 Dec 2026", 40, 8));

        activities.Add(new Swimming("02 Dec 2026", 50, 20));
        activities.Add(new Swimming("03 Dec 2026", 60, 35));

        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}