using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Events;

public class DetailsModel : PageModel
{
    private readonly IEventService _svc;
    public DetailsModel(IEventService svc) => _svc = svc;

    public Event Event { get; set; } = default!;
    public EventRegistration? MyRegistration { get; set; }

    public IActionResult OnGet(int id)
    {
        if (!Load(id)) return NotFound();
        return Page();
    }

    public IActionResult OnPostRegister(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToPage("/Account/Login", new { returnUrl = Url.Page("/Events/Details", new { id }) });
        if (!User.IsInRole(Roles.Student)) return Forbid();

        var (ok, msg) = _svc.Register(id, User.UserId());
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage(new { id });
    }

    private bool Load(int id)
    {
        var ev = _svc.GetEvent(id);
        // Visitors can only see published (or cancelled) events; owner/admin can preview drafts.
        if (ev == null || (ev.Status == EventStatus.Draft && !(User.Identity?.IsAuthenticated == true && _svc.CanEdit(ev, User.UserId(), User.IsAdmin()))))
            return false;
        Event = ev;
        if (User.Identity?.IsAuthenticated == true) MyRegistration = _svc.GetRegistration(id, User.UserId());
        return true;
    }
}
