using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Admin;

public class UsersModel : PageModel
{
    private readonly IEventService _svc;
    public UsersModel(IEventService svc) => _svc = svc;

    public List<AppUser> Users { get; set; } = new();

    public void OnGet() => Users = _svc.GetUsers();

    public IActionResult OnPostRole(string id, string role)
    {
        var (ok, msg) = _svc.ChangeUserRole(id, role);
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
