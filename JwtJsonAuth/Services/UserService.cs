using System.Text.Json;

public interface IUserService
{
    User? Authenticate(string username, string? password);
}

public class UserService : IUserService
{
    private readonly string _dataPath = Path.Combine(AppContext.BaseDirectory, "data.json");
    private List<User> _users;

    public UserService()
    {
        var json = File.ReadAllText(_dataPath);
        _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    public User? Authenticate(string username, string? password)
    {
        return password == null 
            ? _users.FirstOrDefault(u => u.Username == username) 
            : _users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }
}
