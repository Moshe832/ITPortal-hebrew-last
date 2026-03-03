using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

[Authorize(Roles = "Admin")]
public class AdminModel : PageModel
{
    private readonly DataService _data;

    public List<SystemEntry> Systems { get; private set; } = new();
    public List<GuideEntry> Guides { get; private set; } = new();
    public List<ToolEntry> Tools { get; private set; } = new();
    public List<MonitoringEntry> MonitoringLinks { get; private set; } = new();
    public List<ContactEntry> Contacts { get; private set; } = new();
    public List<UserRecord> Users { get; private set; } = new();
    public string SuccessMessage { get; private set; } = string.Empty;
    public string ErrorMessage { get; private set; } = string.Empty;

    public AdminModel(DataService data) => _data = data;

    public void OnGet()
    {
        LoadAll();
        if (TempData["Success"] is string s) SuccessMessage = s;
        if (TempData["Error"] is string e) ErrorMessage = e;
    }

    private void LoadAll()
    {
        Systems = _data.GetSystems();
        Guides = _data.GetGuides();
        Tools = _data.GetTools();
        MonitoringLinks = _data.GetMonitoring();
        Contacts = _data.GetContacts();
        Users = _data.GetUsers();
    }

    // ── SYSTEMS ──────────────────────────────────────────────────────────────
    public IActionResult OnPostSaveSystem(string Id, string Name, string Description,
        string Status, string Icon, string ServersRaw)
    {
        try
        {
            var systems = _data.GetSystems();
            var servers = ParseServers(ServersRaw);
            if (string.IsNullOrWhiteSpace(Id))
                systems.Add(new SystemEntry { Id = Guid.NewGuid().ToString(), Name = Name, Description = Description, Status = Status, Icon = Icon, Servers = servers });
            else
            {
                var e = systems.FirstOrDefault(s => s.Id == Id);
                if (e != null) { e.Name = Name; e.Description = Description; e.Status = Status; e.Icon = Icon; e.Servers = servers; }
            }
            _data.SaveSystems(systems);
            TempData["Success"] = "המערכת נשמרה בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteSystem(string id)
    {
        var list = _data.GetSystems(); list.RemoveAll(s => s.Id == id); _data.SaveSystems(list);
        TempData["Success"] = "המערכת נמחקה."; return RedirectToPage();
    }

    // ── GUIDES ───────────────────────────────────────────────────────────────
    public IActionResult OnPostSaveGuide(string Id, string Title, string Category,
        string Summary, string Difficulty, string EstimatedTime, string Author, string StepsRaw)
    {
        try
        {
            var guides = _data.GetGuides();
            var steps = StepsRaw?.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s.Length > 0).ToList() ?? new();
            if (string.IsNullOrWhiteSpace(Id))
                guides.Add(new GuideEntry { Id = Guid.NewGuid().ToString(), Title = Title, Category = Category, Summary = Summary, Difficulty = Difficulty, EstimatedTime = EstimatedTime, Author = Author, LastUpdated = DateTime.Now.ToString("yyyy-MM-dd"), Steps = steps });
            else
            {
                var e = guides.FirstOrDefault(g => g.Id == Id);
                if (e != null) { e.Title = Title; e.Category = Category; e.Summary = Summary; e.Difficulty = Difficulty; e.EstimatedTime = EstimatedTime; e.Author = Author; e.LastUpdated = DateTime.Now.ToString("yyyy-MM-dd"); e.Steps = steps; }
            }
            _data.SaveGuides(guides);
            TempData["Success"] = "המדריך נשמר בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteGuide(string id)
    {
        var list = _data.GetGuides(); list.RemoveAll(g => g.Id == id); _data.SaveGuides(list);
        TempData["Success"] = "המדריך נמחק."; return RedirectToPage();
    }

    // ── TOOLS ────────────────────────────────────────────────────────────────
    public IActionResult OnPostSaveTool(string Id, string Name, string GroupName,
        string Description, string Url, string Icon, bool External)
    {
        try
        {
            var tools = _data.GetTools();
            if (string.IsNullOrWhiteSpace(Id))
                tools.Add(new ToolEntry { Id = Guid.NewGuid().ToString(), Name = Name, GroupName = GroupName, Description = Description, Url = Url, Icon = Icon, External = External });
            else
            {
                var e = tools.FirstOrDefault(t => t.Id == Id);
                if (e != null) { e.Name = Name; e.GroupName = GroupName; e.Description = Description; e.Url = Url; e.Icon = Icon; e.External = External; }
            }
            _data.SaveTools(tools);
            TempData["Success"] = "הכלי נשמר בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteTool(string id)
    {
        var list = _data.GetTools(); list.RemoveAll(t => t.Id == id); _data.SaveTools(list);
        TempData["Success"] = "הכלי נמחק."; return RedirectToPage();
    }

    // ── MONITORING ───────────────────────────────────────────────────────────
    public IActionResult OnPostSaveMonitoring(string Id, string Name, string Category,
        string Description, string Url, string Icon)
    {
        try
        {
            var items = _data.GetMonitoring();
            if (string.IsNullOrWhiteSpace(Id))
                items.Add(new MonitoringEntry { Id = Guid.NewGuid().ToString(), Name = Name, Category = Category, Description = Description, Url = Url, Icon = Icon });
            else
            {
                var e = items.FirstOrDefault(m => m.Id == Id);
                if (e != null) { e.Name = Name; e.Category = Category; e.Description = Description; e.Url = Url; e.Icon = Icon; }
            }
            _data.SaveMonitoring(items);
            TempData["Success"] = "קישור הניטור נשמר בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteMonitoring(string id)
    {
        var list = _data.GetMonitoring(); list.RemoveAll(m => m.Id == id); _data.SaveMonitoring(list);
        TempData["Success"] = "קישור הניטור נמחק."; return RedirectToPage();
    }

    // ── CONTACTS ─────────────────────────────────────────────────────────────
    public IActionResult OnPostSaveContact(string Id, string Name, string Role,
        string Phone, string Email, string Teams, string Icon, string Specialty)
    {
        try
        {
            var contacts = _data.GetContacts();
            if (string.IsNullOrWhiteSpace(Id))
                contacts.Add(new ContactEntry { Id = Guid.NewGuid().ToString(), Name = Name, Role = Role, Phone = Phone, Email = Email, Teams = Teams, Icon = Icon, Specialty = Specialty });
            else
            {
                var e = contacts.FirstOrDefault(c => c.Id == Id);
                if (e != null) { e.Name = Name; e.Role = Role; e.Phone = Phone; e.Email = Email; e.Teams = Teams; e.Icon = Icon; e.Specialty = Specialty; }
            }
            _data.SaveContacts(contacts);
            TempData["Success"] = "איש הקשר נשמר בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteContact(string id)
    {
        var list = _data.GetContacts(); list.RemoveAll(c => c.Id == id); _data.SaveContacts(list);
        TempData["Success"] = "איש הקשר נמחק."; return RedirectToPage();
    }

    // ── USERS ────────────────────────────────────────────────────────────────
    public IActionResult OnPostSaveUser(string Id, string Username, string Password,
        string Role, string FullName, string Email)
    {
        try
        {
            var users = _data.GetUsers();
            if (string.IsNullOrWhiteSpace(Id))
            {
                if (users.Any(u => string.Equals(u.Username, Username, StringComparison.OrdinalIgnoreCase)))
                { TempData["Error"] = "שם המשתמש כבר קיים."; return RedirectToPage(); }
                users.Add(new UserRecord { Username = Username, Password = Password, Role = Role, FullName = FullName, Email = Email });
            }
            else
            {
                var e = users.FirstOrDefault(u => u.Username == Id);
                if (e != null)
                {
                    e.FullName = FullName; e.Email = Email; e.Role = Role;
                    if (!string.IsNullOrWhiteSpace(Password)) e.Password = Password;
                }
            }
            _data.SaveUsers(users);
            TempData["Success"] = "המשתמש נשמר בהצלחה.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToPage();
    }

    public IActionResult OnPostDeleteUser(string id)
    {
        if (string.Equals(id, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
        { TempData["Error"] = "לא ניתן למחוק את המשתמש הנוכחי."; return RedirectToPage(); }
        var list = _data.GetUsers(); list.RemoveAll(u => u.Username == id); _data.SaveUsers(list);
        TempData["Success"] = "המשתמש נמחק."; return RedirectToPage();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static List<ServerEntry> ParseServers(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new();
        return raw.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim().Split(','))
            .Where(parts => parts.Length >= 2)
            .Select(parts => new ServerEntry
            {
                Name      = parts.Length > 0 ? parts[0].Trim() : "",
                Domain    = parts.Length > 1 ? parts[1].Trim() : "",
                IpAddress = parts.Length > 2 ? parts[2].Trim() : "",
                Role      = parts.Length > 3 ? parts[3].Trim() : "",
                OS        = parts.Length > 4 ? string.Join(",", parts.Skip(4)).Trim() : ""
            }).ToList();
    }
}
