using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Admin;

public class UsersModel : PageModel
{
    private readonly IAccountService _accounts;
    public UsersModel(IAccountService accounts) => _accounts = accounts;

    public List<AppUser> Users { get; set; } = new();

    public async Task OnGetAsync() => Users = await _accounts.GetUsersAsync();

    public async Task<IActionResult> OnPostRoleAsync(string id, string role)
    {
        var (ok, msg) = await _accounts.ChangeRoleAsync(id, role, User.UserId());
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
