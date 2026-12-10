using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Admin;

public class ReportsModel : PageModel
{
    private readonly IEventService _svc;
    public ReportsModel(IEventService svc) => _svc = svc;

    public ReportStats Stats { get; set; } = new();

    public void OnGet() => Stats = _svc.GetStats();
}
