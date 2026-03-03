using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

[Authorize]
public class SystemsModel : PageModel
{
    private readonly DataService _data;
    public List<SystemEntry> Systems { get; private set; } = new();

    public SystemsModel(DataService data) => _data = data;

    public void OnGet() => Systems = _data.GetSystems();
}
