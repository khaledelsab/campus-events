using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly IAccountService _accounts;
    public LogoutModel(IAccountService accounts) => _accounts = accounts;

    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        await _accounts.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
