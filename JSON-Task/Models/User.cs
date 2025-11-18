namespace JSON_Task.Models;

class User
{
    private static int _defaultId = 0;
    public int Id;
    public string Name;
    public string Username;
    public string Email;
    public string PhoneNumber;
    public bool IsUserDeleted;


    public User(string name, string username, string email, string phoneNumber)
    {
        Id = _defaultId;
        Name = name;
        Username = username;
        Email = email;
        PhoneNumber = phoneNumber;
        IsUserDeleted = false;
        _defaultId++;
    }

    public void ShowUserInfo()
    {
        Console.WriteLine($"Id: {Id} | Name: {Name} | Username: {Username} | Email: {Email} | PhoneNumber: {PhoneNumber}");
    }
}
