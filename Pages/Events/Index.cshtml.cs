using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Events;

public class IndexModel : PageModel
{
    private readonly IEventService _svc;
    public IndexModel(IEventService svc) => _svc = svc;

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? From { get; set; }
    [BindProperty(SupportsGet = true)] public bool AvailableOnly { get; set; }
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public PagedResult<Event> Result { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public void OnGet()
    {
        Categories = _svc.GetCategories();
        Result = _svc.SearchEvents(Search, CategoryId, From, AvailableOnly, PageNumber, pageSize: 6);
    }
}
