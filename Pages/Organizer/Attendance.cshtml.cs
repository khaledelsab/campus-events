using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Organizer;

public class AttendanceModel : PageModel
{
    private readonly IEventService _svc;
    public AttendanceModel(IEventService svc) => _svc = svc;

    public Event Event { get; set; } = default!;
    public List<EventRegistration> Registrations { get; set; } = new();

    public IActionResult OnGet(int eventId) => Load(eventId) ? Page() : NotFound();

    public IActionResult OnPost(int eventId, int registrationId, AttendanceStatus status)
    {
        var (ok, msg) = _svc.MarkAttendance(registrationId, status, User.UserId(), User.IsAdmin());
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage(new { eventId });
    }

    private bool Load(int eventId)
    {
        var ev = _svc.GetEvent(eventId);
        if (ev == null || !_svc.CanEdit(ev, User.UserId(), User.IsAdmin())) return false;
        Event = ev;
        Registrations = _svc.GetEventRegistrations(eventId);
        return true;
    }
}
