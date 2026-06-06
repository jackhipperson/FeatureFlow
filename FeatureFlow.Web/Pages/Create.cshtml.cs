namespace FeatureFlow.Web.Pages;

using FeatureFlow.Core.Interfaces;
using FeatureFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CreateModel : PageModel
{
    private readonly IFeatureRequestService _service;

    public CreateModel(IFeatureRequestService service) => _service = service;

    [BindProperty] public new FeatureRequest Request { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _service.CreateAsync(Request);
        return RedirectToPage("/Index");
    }
}
