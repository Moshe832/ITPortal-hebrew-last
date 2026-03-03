using ITPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITPortal.Pages;

[Authorize]
public class ContactsModel : PageModel
{
    private readonly DataService _data;
    public List<ContactEntry> Contacts { get; private set; } = new();

    public ContactsModel(DataService data) => _data = data;

    public void OnGet() => Contacts = _data.GetContacts();
}
