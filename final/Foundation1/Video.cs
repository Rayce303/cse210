class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();

    public int ReturnNumberOfComments()
    {
        return _comments.Count;
    }

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }

    public void PrintStats()
    {
        Console.WriteLine($"'{_title}' by {_author}.");
        Console.WriteLine($"Comments: {ReturnNumberOfComments()}");
    }

    public void AddComment(Comment text)
    {
        _comments.Add(text);
    }

    public void PrintComments()
    {
        Console.WriteLine("Comments:");
        foreach(Comment comment in _comments)
        {
            comment.DisplayComment();
        }
    }
}