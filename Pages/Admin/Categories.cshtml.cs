using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusEvents.Pages.Admin;

public class CategoriesModel : PageModel
{
    private readonly IEventService _svc;
    public CategoriesModel(IEventService svc) => _svc = svc;

    public List<Category> Categories { get; set; } = new();
    [BindProperty] public Category NewCategory { get; set; } = new();

    public void OnGet() => Categories = _svc.GetCategories();

    public IActionResult OnPost()
    {
        Categories = _svc.GetCategories();
        if (!ModelState.IsValid) return Page();
        var (ok, msg) = _svc.AddCategory(NewCategory);
        if (!ok) { ModelState.AddModelError("", msg); return Page(); }
        TempData["Success"] = msg;
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        var (ok, msg) = _svc.DeleteCategory(id);
        TempData[ok ? "Success" : "Error"] = msg;
        return RedirectToPage();
    }
}
