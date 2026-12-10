using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Organizer.Events;

public class CreateModel : PageModel
{
    private readonly IEventService _svc;
    public CreateModel(IEventService svc) => _svc = svc;

    [BindProperty] public EventInput Input { get; set; } = new();

    public void OnGet() => FillLists();

    public IActionResult OnPost()
    {
        FillLists();
        if (!ModelState.IsValid) return Page();
        Input.Id = 0;
        var (ok, msg, _) = _svc.SaveEvent(Input, User.UserId(), User.Identity!.Name ?? "", User.IsAdmin());
        if (!ok) { ModelState.AddModelError("", msg); return Page(); }
        TempData["Success"] = "Event created as draft. Publish it when you are ready.";
        return RedirectToPage("Index");
    }

    private void FillLists() => ViewData["Categories"] = new SelectList(_svc.GetCategories(), "Id", "Name");
}
