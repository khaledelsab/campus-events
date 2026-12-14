using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class ProfileModel : PageModel
{
    private readonly IAccountService _accounts;
    public ProfileModel(IAccountService accounts) => _accounts = accounts;

    [BindProperty] public ProfileInput Input { get; set; } = new();
    public string Email { get; set; } = "";

    public async Task<IActionResult> OnGetAsync()
    {
        var u = await _accounts.GetUserAsync(User.UserId());
        if (u == null) return NotFound();
        Email = u.Email;
        Input = new ProfileInput { FullName = u.FullName, Phone = u.Phone };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Email = (await _accounts.GetUserAsync(User.UserId()))?.Email ?? "";
        if (!ModelState.IsValid) return Page();
        var (ok, msg) = await _accounts.UpdateProfileAsync(User.UserId(), Input);
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
