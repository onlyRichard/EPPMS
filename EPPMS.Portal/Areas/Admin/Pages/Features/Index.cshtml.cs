using EPPMS.Application.DTOs.Feature;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Features;

public class IndexModel : PageModel
{
    private readonly IFeatureService _featureService;
    private readonly ILogger<IndexModel> _logger;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(IFeatureService featureService, ILogger<IndexModel> logger, ICurrentUserService currentUserService    )
    {
        ArgumentNullException.ThrowIfNull(featureService);
        ArgumentNullException.ThrowIfNull(logger);
        _featureService = featureService;
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public List<FeatureDetailsDTO> Features { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            Features = await _featureService.GetFeaturesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load features.");

            TempData["Error"] = ex.Message;

            Features = [];
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int featureid)
    {
        try
        {
            await _featureService.DeleteFeatureAsync(featureid, _currentUserService.MSID);
            TempData["Success"] = "Feature deleted successfully.";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete feature.");
            TempData["Error"] = "Failed to delete feature.";
            return RedirectToPage();
        }
    }
}