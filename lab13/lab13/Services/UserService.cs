using lab13.Models;

namespace lab13.Services;

public class UserService
{
    private readonly List<User> _users = new()
    {
        new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin", Email = "admin@example.com" },
        new User { Id = 2, Username = "user", Password = "user123", Role = "User", Email = "user@example.com" },
    };

    public User? GetUser(string username, string password)
    {
        return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }

    public User? GetUserById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }
}