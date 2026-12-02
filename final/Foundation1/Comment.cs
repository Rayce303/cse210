class Comment
{
    private string _author;
    private string _commentText;

    public Comment(string author, string text)
    {
        _author = author;
        _commentText = text;
    }

    public void DisplayComment()
    {
        Console.WriteLine($" --{_author}: '{_commentText}'");
    }
}