using System;

class Program
{
    static void Main(string[] args)
    {
        Running run = new Running("Dec 9, 2026", 5.0, 2.0);
        Cycling bike = new Cycling("Apr 11, 2026", 10.0, 5.0);
        Swimming swim = new Swimming("Jan 30, 2027", 3.0, 10);

        List<Activity> activities = new List<Activity> {run, bike, swim};

        Console.Clear();
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.Summary());
        }
    }
}