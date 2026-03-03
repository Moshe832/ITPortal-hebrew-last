using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

public class ToolGroup
{
    public string GroupName { get; set; } = string.Empty;
    public List<ToolEntry> Tools { get; set; } = new();
}

[Authorize]
public class ToolsModel : PageModel
{
    private readonly DataService _data;
    public List<ToolGroup> ToolGroups { get; private set; } = new();

    public ToolsModel(DataService data) => _data = data;

    public void OnGet()
    {
        var tools = _data.GetTools();
        ToolGroups = tools
            .GroupBy(t => t.GroupName)
            .Select(g => new ToolGroup { GroupName = g.Key, Tools = g.ToList() })
            .ToList();
    }
}
