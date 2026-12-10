using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Student;

public class MyRegistrationsModel : PageModel
{
    private readonly IEventService _svc;
    public MyRegistrationsModel(IEventService svc) => _svc = svc;

    public List<EventRegistration> Registrations { get; set; } = new();

    public void OnGet() => Registrations = _svc.GetStudentRegistrations(User.UserId());

    public IActionResult OnPostCancel(int id)
    {
        var (ok, msg) = _svc.CancelRegistration(id, User.UserId());
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
