using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Organizer.Events;

public class IndexModel : PageModel
{
    private readonly IEventService _svc;
    public IndexModel(IEventService svc) => _svc = svc;

    public List<Event> Events { get; set; } = new();

    public void OnGet() => Events = _svc.GetOrganizerEvents(User.UserId(), User.IsAdmin());

    public IActionResult OnPostPublish(int id) => Change(id, EventStatus.Published);
    public IActionResult OnPostUnpublish(int id) => Change(id, EventStatus.Draft);
    public IActionResult OnPostCancel(int id) => Change(id, EventStatus.Cancelled);

    private IActionResult Change(int id, EventStatus status)
    {
        var (ok, msg) = _svc.SetEventStatus(id, status, User.UserId(), User.IsAdmin());
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
