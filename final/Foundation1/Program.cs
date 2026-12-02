using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("How to fix a bike chain", "Steven H", 3);
        Comment comment1 = new Comment("Bob", "So helpful! Thanks.");
        Comment comment2 = new Comment("Jeff", "Short and to the point.");
        Comment comment3 = new Comment("That guy", "This is lame.");
        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);

        Video video2 = new Video("Table Etiquite for Dummies", "The Snazzy Club", 11);
        Comment comment4 = new Comment("Evan", "How do you fold the napkin so nicely?");
        Comment comment5 = new Comment("WaffleMan82", "Thanks. I'm gonna use this on my date.");
        Comment comment6 = new Comment("That guy", "This is lame.");
        Comment comment13 = new Comment("Tammy", "The tablecloth looks so pretty.");
        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);
        video2.AddComment(comment13);

        Video video3 = new Video("The Adventures of Squish Fish", "Jamie's Animations", 6);
        Comment comment7 = new Comment("Nancy", "The art style is so cute!");
        Comment comment8 = new Comment("TomDaBomb", "How did u animate this??");
        Comment comment9 = new Comment("That guy", "This is lame.");
        video3.AddComment(comment7);
        video3.AddComment(comment8);
        video3.AddComment(comment9);

        Video video4 = new Video("Devlog Episode 4", "Albert From Sweden", 2);
        Comment comment10 = new Comment("Freddy", "Off to a good start!");
        Comment comment11 = new Comment("WaffleMan82", "You taught yourself how to do this?!");
        Comment comment12 = new Comment("That guy", "This is kinda okay.");
        video4.AddComment(comment10);
        video4.AddComment(comment11);
        video4.AddComment(comment12);

        List<Video> _videos = new List<Video>{video1, video2, video3, video4};

        foreach(Video video in _videos)
        {
            video.PrintStats();
            video.PrintComments();
            Console.WriteLine();
        }
    }
}