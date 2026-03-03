using System.Text.Json;

namespace ITPortal.Services;

public class UserService
{
    private readonly string _usersPath;

    public UserService(IWebHostEnvironment env)
    {
        _usersPath = Path.Combine(env.ContentRootPath, "Data", "users.json");
    }

    public UserRecord? Validate(string username, string password)
    {
        var users = GetAll();
        return users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }

    private List<UserRecord> GetAll()
    {
        if (!File.Exists(_usersPath)) return new();
        return JsonSerializer.Deserialize<List<UserRecord>>(File.ReadAllText(_usersPath)) ?? new();
    }
}
