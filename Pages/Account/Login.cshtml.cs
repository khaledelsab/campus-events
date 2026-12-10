using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IEventService _svc;
    public LoginModel(IEventService svc) => _svc = svc;

    [BindProperty] public LoginInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = _svc.ValidateLogin(Input.Email, Input.Password);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return Page();
        }

        await SignInUser(HttpContext, user, Input.RememberMe);
        return !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl) : RedirectToPage("/Index");
    }

    // BACKEND: replace with SignInManager.PasswordSignInAsync
    public static Task SignInUser(HttpContext ctx, AppUser user, bool remember)
    {
        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email), new(ClaimTypes.Role, user.Role) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies"));
        return ctx.SignInAsync("Cookies", principal, new AuthenticationProperties { IsPersistent = remember });
    }
}
