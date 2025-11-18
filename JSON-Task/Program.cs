using System.IO;
using JSON_Task.Models;
using Newtonsoft.Json;

namespace JSON_Task;

internal class Program
{
    static void Main(string[] args)
    {

        DirectoryInfo directoryInfo = new DirectoryInfo(Directory.GetCurrentDirectory());

        string postsPath = $"{directoryInfo.Parent.Parent.Parent}/posts.json";
        string userspath = $"{directoryInfo.Parent.Parent.Parent}/users.json";
        //File.Create(postsPath);
        //File.Create(userspath);

        List<User> users = new List<User>();
        List<Post> posts = new List<Post>();


start:
        Console.WriteLine("1. Users");
        Console.WriteLine("2. Posts");
        Console.WriteLine("3. Create User");
        Console.WriteLine("4. Create Post");
        Console.WriteLine("5. Show User`s Posts");
        Console.WriteLine("6. Exit");
        Console.Write("Enter a choice: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
userPart:
                Console.WriteLine("-------------------------------");
                Console.WriteLine("---------User options----------");
                Console.WriteLine("-------------------------------");
                Console.WriteLine("1. Update user");
                Console.WriteLine("2. Show Users Info");
                Console.WriteLine("3.Delete User");
                Console.WriteLine("4. Exit");
                Console.Write("Enter a choice: ");
                string userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "1":
                        try
                        {
                            Console.Write("Enter Id of the user to update: ");
                            int userIdToUpdate = Convert.ToInt32(Console.ReadLine());

                            User userToUpdate = users.Find(u => u.Id == userIdToUpdate && !u.IsUserDeleted);

                            if (userToUpdate != null)
                            {
                                Console.Write($"Updating User ID: {userToUpdate.Id}");

                                Console.Write($"\nEnter new name: ");
                                string newName = Console.ReadLine();
                                userToUpdate.Name = newName;

                                Console.Write($"Enter new username: ");
                                string newUsername = Console.ReadLine();
                                userToUpdate.Username = newUsername;

                                Console.Write($"Enter new email: ");
                                string newEmail = Console.ReadLine();
                                userToUpdate.Email = newEmail;

                                Console.Write($"Enter new phone number: ");
                                string newPhoneNumber = Console.ReadLine();
                                userToUpdate.PhoneNumber = newPhoneNumber;

                                Console.WriteLine("\nUser updated successfully!");

                                using (StreamWriter sw = new StreamWriter(userspath))
                                {
                                    sw.Write(JsonConvert.SerializeObject(users, Formatting.Indented));
                                }
                            }
                            else
                            {
                                Console.WriteLine($"User with Id {userIdToUpdate} not found or is deleted!");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input! ID must be a number.");
                        }

                        goto userPart;
                    case "2":
                        var usersToShow = users.Where(u => !u.IsUserDeleted).ToList();

                        if (usersToShow.Count == 0)
                        {
                            Console.WriteLine("No users to show !");
                            goto userPart;
                        }

                        using (StreamReader sr = new StreamReader(userspath))
                        {
                            foreach (var item in usersToShow)
                            {
                                Console.WriteLine("--------------------------------------------------------------------------");
                                item.ShowUserInfo();
                                Console.WriteLine("--------------------------------------------------------------------------");
                            }
                        }
                        goto userPart;
                    case "3":
                        try
                        {
                            Console.Write("Enter Id of the user to delete:");
                            int userIdToDelete = Convert.ToInt32(Console.ReadLine());

                            User userToDelte = users.Find(u => u.Id == userIdToDelete && !u.IsUserDeleted);

                            if (userToDelte != null)
                            {
                                userToDelte.IsUserDeleted = true;
                                Console.WriteLine($"Post with id {userIdToDelete} deleted !");
                            }
                            else
                            {
                                Console.WriteLine($"Id {userIdToDelete} not found !");
                            }


                            using (StreamWriter sw = new StreamWriter(userspath))
                            {
                                sw.Write(JsonConvert.SerializeObject(users, Formatting.Indented));
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input! ID must be a number.");
                        }
                        goto userPart;
                    case "4":
                        goto start;
                    default:
                        Console.WriteLine("Invalid option. Try again ...");
                        goto userPart;
                }
            case "2":
postPart:
                Console.WriteLine("-------------------------------");
                Console.WriteLine("---------Post options----------");
                Console.WriteLine("-------------------------------");
                Console.WriteLine("1. Update post");
                Console.WriteLine("2. Show Posts Info");
                Console.WriteLine("3.Delete Post");
                Console.WriteLine("4. Exit");
                Console.Write("Enter a choice: ");
                string postChoice = Console.ReadLine();

                switch (postChoice)
                {
                    case "1":
                        try
                        {
                            Console.Write("Enter Id of the post to update:");
                            int postIdToUpdate = Convert.ToInt32(Console.ReadLine());

                            Post postToUpdate = posts.Find(p => p.Id == postIdToUpdate && !p.IsPostDeleted);

                            if (postToUpdate != null)
                            {
                                Console.WriteLine($"Updating User ID: {postToUpdate.Id}");

                                Console.Write($"Enter new title: ");
                                string newTitle = Console.ReadLine();
                                postToUpdate.Title = newTitle;

                                Console.Write($"Enter new body:");
                                string newBody = Console.ReadLine();
                                postToUpdate.Body = newBody;


                                Console.WriteLine("\nPost updated successfully!");
                            }
                            else
                            {
                                Console.WriteLine($"Post with Id {postIdToUpdate} not found or is deleted!");
                            }

                            using (StreamWriter sw = new StreamWriter(postsPath))
                            {
                                sw.Write(JsonConvert.SerializeObject(posts, Formatting.Indented));
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input! ID must be a number.");
                        }
                        goto postPart;
                    case "2":

                        var postsToShow = posts.Where(p => !p.IsPostDeleted).ToList();

                        if (postsToShow.Count == 0)
                        {
                            Console.WriteLine("No posts to show !");
                            goto postPart;
                        }

                        foreach (var post in postsToShow)
                        {
                            Console.WriteLine("--------------------------------------------------------------------------");
                            post.ShowPostInfo();
                            Console.WriteLine("--------------------------------------------------------------------------");
                        }

                        goto postPart;
                    case "3":
                        try
                        {
                            Console.Write("Enter Id of the post to delete:");
                            int postId = Convert.ToInt32(Console.ReadLine());


                            Post postToDelete = posts.Find(p => p.Id == postId && !p.IsPostDeleted);

                            if (postToDelete != null)
                            {
                                postToDelete.IsPostDeleted = true;
                                Console.WriteLine($"Post with id {postId} deleted !");
                            }
                            else
                            {
                                Console.WriteLine($"Id {postId} not found !");
                            }

                            using (StreamWriter sw = new StreamWriter(postsPath))
                            {
                                sw.Write(JsonConvert.SerializeObject(posts, Formatting.Indented));
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input! ID must be a number.");
                        }

                        goto postPart;
                    case "4":
                        goto start;
                    default:
                        Console.WriteLine("Invalid option. Try again ...");
                        goto postPart;
                }
            case "3":
                Console.Write("Enter name:");
                string name = Console.ReadLine();
                Console.Write("Enter username: ");
                string username = Console.ReadLine();

                if (name == "" || username == "")
                {
                    Console.WriteLine("Name and surname cannot be null!");
                    goto start;
                }

                Console.Write("Enter email: ");
                string email = Console.ReadLine();
                Console.Write("Enter phone number: ");
                string phoneNumber = Console.ReadLine();

                User newUser = new User(name, username, email, phoneNumber);
                users.Add(newUser);

                using (StreamWriter sw = new StreamWriter(userspath))
                {
                    sw.Write(JsonConvert.SerializeObject(users, Formatting.Indented));
                }

                goto start;
            case "4":
                try
                {
                    Console.Write("Enter userId:");
                    int userId = Convert.ToInt32(Console.ReadLine());

                    User existingUser = users.Find(u => u.Id == userId && !u.IsUserDeleted);

                    if (existingUser == null)
                    {
                        Console.WriteLine($"User with ID {userId} not found!");
                        goto start;
                    }

                    Console.Write("Enter title: ");
                    string title = Console.ReadLine();

                    Console.Write("Enter body: ");
                    string body = Console.ReadLine();

                    Post newPost = new Post(userId, title, body);
                    posts.Add(newPost);

                    using (StreamWriter sw = new StreamWriter(postsPath))
                    {
                        sw.Write(JsonConvert.SerializeObject(posts, Formatting.Indented));
                    }
                    Console.WriteLine("Post created successfully!");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. ID must be number !");
                }
                goto start;
            case "5":
                try
                {
                    Console.Write("Enter User ID: ");
                    int userID = int.Parse(Console.ReadLine());

                    User user = users.Find(u => u.Id == userID && !u.IsUserDeleted);

                    if (user == null)
                    {
                        Console.WriteLine($"User with ID {userID} not found!");
                        goto start;
                    }

                    var userPosts = posts.Where(p => p.UserId == userID && !p.IsPostDeleted).ToList();

                    if (userPosts.Count == 0)
                    {
                        Console.WriteLine("No posts found for this user.");
                        goto start;
                    }

                    Console.WriteLine($"\n--- Posts by User ID {userID} ---");
                    foreach (var post in userPosts)
                    {
                        Console.WriteLine("------------------------------------------------");
                        Console.WriteLine($"ID: {post.Id} \nTitle: {post.Title} \nBody: {post.Body}");
                        Console.WriteLine("------------------------------------------------");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input! ID must be a number.");
                }
                goto start;
            case "6":
                break;
            default:
                Console.WriteLine("Invalid option. Try again ...");
                goto start;
        }
    }
}



