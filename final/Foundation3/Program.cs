using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("12 W 800 N, Coolsville CA, 83462");
        Address receptionAddress = new Address("890 W 3 S, Bright Falls WA, 88103");
        Address outdoorAddress = new Address("920 E 6 S, TotallyRealPlace ID, 83442");

        Lecture lecture = new Lecture("Playback Time", "An inspiring speech about taking risks and healing from breakups", "07-18-2026", "2:00 PM", lectureAddress, "Carson Clay", 855);
        Reception reception = new Reception("Departure Signing & Meet-up", "Get your copy of 'Departure' signed by the award-winning author: Alan Wake!", "04-4-2007", "10:00 AM", receptionAddress, "wbarry@someEmail.com");
        Outdoor outdoor = new Outdoor("Firework Show", "Gather with the town and watch the fireworks!", "07-04-2026", "9:00 PM", outdoorAddress, "Clear skies!");

        Console.WriteLine(lecture.ShortMessage());
        Console.WriteLine("------");
        Console.WriteLine(lecture.StandardMessage());
        Console.WriteLine("------");
        Console.WriteLine(lecture.FullMessage());
        Console.WriteLine();
        Console.WriteLine(reception.ShortMessage());
        Console.WriteLine("------");
        Console.WriteLine(reception.StandardMessage());
        Console.WriteLine("------");
        Console.WriteLine(reception.FullMessage());
        Console.WriteLine();
        Console.WriteLine(outdoor.ShortMessage());
        Console.WriteLine("------");
        Console.WriteLine(outdoor.StandardMessage());
        Console.WriteLine("------");
        Console.WriteLine(outdoor.FullMessage());
    }
}