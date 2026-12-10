using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IEventService _svc;
    public RegisterModel(IEventService svc) => _svc = svc;

    [BindProperty] public RegisterInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var (ok, msg, user) = _svc.RegisterStudent(Input);
        if (!ok || user == null)
        {
            ModelState.AddModelError("", msg);
            return Page();
        }
        await LoginModel.SignInUser(HttpContext, user, false);
        TempData["Success"] = "Welcome! Your account has been created.";
        return RedirectToPage("/Index");
    }
}
