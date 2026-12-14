using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IAccountService _accounts;
    public LoginModel(IAccountService accounts) => _accounts = accounts;

    [BindProperty] public LoginInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (!await _accounts.SignInAsync(Input.Email, Input.Password, Input.RememberMe))
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return Page();
        }

        return !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl) : RedirectToPage("/Index");
    }
}
