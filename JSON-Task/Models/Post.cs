namespace JSON_Task.Models;

class Post
{
    private static int _defaultId = 0;
    public int UserId;
    public int Id = 0;
    public string Title;
    public string Body;
    public bool IsPostDeleted;

    public Post(int userId, string title, string body)
    {
        Id = _defaultId;
        UserId = userId;
        Title = title;
        Body = body;
        IsPostDeleted = false;
        _defaultId++;
    }

    public void ShowPostInfo()
    {
        Console.WriteLine($"Id: {Id} | UserId: {UserId} Title: {Title} Body: {Body}");
    }
}
