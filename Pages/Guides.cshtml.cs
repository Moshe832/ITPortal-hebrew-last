using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

[Authorize]
public class GuidesModel : PageModel
{
    private readonly DataService _data;
    public List<GuideEntry> Guides { get; private set; } = new();
    public List<string> Categories { get; private set; } = new();

    public GuidesModel(DataService data) => _data = data;

    public void OnGet()
    {
        Guides = _data.GetGuides();
        Categories = Guides.Select(g => g.Category).Distinct().OrderBy(c => c).ToList();
    }
}
