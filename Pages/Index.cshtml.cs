using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages;

public class IndexModel : PageModel
{
    private readonly IEventService _svc;
    public IndexModel(IEventService svc) => _svc = svc;

    public List<Event> Upcoming { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public void OnGet()
    {
        Upcoming = _svc.GetUpcoming(6);
        Categories = _svc.GetCategories();
    }
}
