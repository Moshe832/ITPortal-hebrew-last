using System.Text.Json;
using System.Text.Json.Serialization;

namespace ITPortal.Services;

public class ServerEntry
{
    public string Name { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string OS { get; set; } = string.Empty;
}

public class SystemEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Operational";
    public string Icon { get; set; } = "🖥️";
    public List<ServerEntry> Servers { get; set; } = new();

    [JsonIgnore]
    public string StatusClass => Status switch
    {
        "Operational" => "green",
        "Maintenance" => "yellow",
        "Degraded" => "red",
        _ => "yellow"
    };
}

public class GuideEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Difficulty { get; set; } = "Beginner";
    public string EstimatedTime { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string LastUpdated { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
    public List<string> Steps { get; set; } = new();

    [JsonIgnore]
    public string DifficultyClass => Difficulty switch
    {
        "Beginner" => "easy",
        "Intermediate" => "medium",
        "Advanced" => "hard",
        _ => "easy"
    };
}

public class ToolEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string GroupName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Icon { get; set; } = "🔧";
    public bool External { get; set; } = false;
}

public class MonitoringEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Icon { get; set; } = "📊";
    public string Category { get; set; } = string.Empty;
}

public class ContactEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Teams { get; set; } = string.Empty;
    public string Icon { get; set; } = "👤";
    public string Specialty { get; set; } = string.Empty;
}

public class UserRecord
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class DataService
{
    private readonly string _dataPath;
    private readonly JsonSerializerOptions _opts = new() { WriteIndented = true };

    public DataService(IWebHostEnvironment env)
    {
        _dataPath = Path.Combine(env.ContentRootPath, "Data");
    }

    public List<SystemEntry> GetSystems() => Load<SystemEntry>("systems.json");
    public void SaveSystems(List<SystemEntry> items) => Save("systems.json", items);

    public List<GuideEntry> GetGuides() => Load<GuideEntry>("guides.json");
    public void SaveGuides(List<GuideEntry> items) => Save("guides.json", items);

    public List<ToolEntry> GetTools() => Load<ToolEntry>("tools.json");
    public void SaveTools(List<ToolEntry> items) => Save("tools.json", items);

    public List<MonitoringEntry> GetMonitoring() => Load<MonitoringEntry>("monitoring.json");
    public void SaveMonitoring(List<MonitoringEntry> items) => Save("monitoring.json", items);

    public List<ContactEntry> GetContacts() => Load<ContactEntry>("contacts.json");
    public void SaveContacts(List<ContactEntry> items) => Save("contacts.json", items);

    public List<UserRecord> GetUsers() => Load<UserRecord>("users.json");
    public void SaveUsers(List<UserRecord> items) => Save("users.json", items);

    private List<T> Load<T>(string filename)
    {
        var path = Path.Combine(_dataPath, filename);
        if (!File.Exists(path)) return new();
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path)) ?? new();
    }

    private void Save<T>(string filename, List<T> data)
    {
        var path = Path.Combine(_dataPath, filename);
        File.WriteAllText(path, JsonSerializer.Serialize(data, _opts));
    }
}
