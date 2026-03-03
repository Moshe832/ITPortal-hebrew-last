using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

[Authorize]
public class MonitoringModel : PageModel
{
    private readonly DataService _data;

    public List<MonitoringEntry> Links { get; private set; } = new();
    public List<string> Categories { get; private set; } = new();

    public MonitoringModel(DataService data) => _data = data;

    public void OnGet()
    {
        Links = _data.GetMonitoring();
        Categories = Links.Select(l => l.Category).Distinct().ToList();
    }
}
