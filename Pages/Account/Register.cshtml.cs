using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IAccountService _accounts;
    public RegisterModel(IAccountService accounts) => _accounts = accounts;

    [BindProperty] public RegisterInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var (ok, msg) = await _accounts.RegisterStudentAsync(Input);
        if (!ok)
        {
            ModelState.AddModelError("", msg);
            return Page();
        }
        TempData["Success"] = "Welcome! Your account has been created.";
        return RedirectToPage("/Index");
    }
}
