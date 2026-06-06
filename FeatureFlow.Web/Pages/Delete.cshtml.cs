namespace FeatureFlow.Web.Pages;

using FeatureFlow.Core.Interfaces;
using FeatureFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DeleteModel : PageModel
{
    private readonly IFeatureRequestService _service;

    public DeleteModel(IFeatureRequestService service) => _service = service;

    public new FeatureRequest Request { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var request = await _service.GetByIdAsync(id);
        if (request is null) return NotFound();
        Request = request;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToPage("/Index");
    }
}
