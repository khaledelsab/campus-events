using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Organizer.Events;

public class EditModel : PageModel
{
    private readonly IEventService _svc;
    public EditModel(IEventService svc) => _svc = svc;

    [BindProperty] public EventInput Input { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var ev = _svc.GetEvent(id);
        if (ev == null) return NotFound();
        if (!_svc.CanEdit(ev, User.UserId(), User.IsAdmin())) return Forbid();   // only owner or admin
        Input = new EventInput {
            Id = ev.Id, Title = ev.Title, Description = ev.Description, Requirements = ev.Requirements, CategoryId = ev.CategoryId,
            Venue = ev.Venue, StartDate = ev.StartDate, EndDate = ev.EndDate, Capacity = ev.Capacity, RegistrationDeadline = ev.RegistrationDeadline };
        FillLists();
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        FillLists();
        var ev = _svc.GetEvent(id);
        if (ev == null) return NotFound();
        if (!_svc.CanEdit(ev, User.UserId(), User.IsAdmin())) return Forbid();
        if (!ModelState.IsValid) return Page();
        Input.Id = id;
        var (ok, msg, _) = _svc.SaveEvent(Input, User.UserId(), User.Identity!.Name ?? "", User.IsAdmin());
        if (!ok) { ModelState.AddModelError("", msg); return Page(); }
        TempData["Success"] = msg;
        return RedirectToPage("Index");
    }

    private void FillLists() => ViewData["Categories"] = new SelectList(_svc.GetCategories(), "Id", "Name");
}
