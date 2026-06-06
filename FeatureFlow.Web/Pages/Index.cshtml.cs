namespace FeatureFlow.Web.Pages;

using FeatureFlow.Core.Enums;
using FeatureFlow.Core.Interfaces;
using FeatureFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    private readonly IFeatureRequestService _service;

    public IndexModel(IFeatureRequestService service) => _service = service;

    public IEnumerable<FeatureRequest> Requests { get; set; } = [];
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public string? Dir { get; set; }

    public async Task OnGetAsync()
    {
        Requests = await _service.GetAllAsync(Sort, Dir);
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int id, Status status)
    {
        await _service.UpdateStatusAsync(id, status);
        return RedirectToPage(new { Sort, Dir });
    }
}
