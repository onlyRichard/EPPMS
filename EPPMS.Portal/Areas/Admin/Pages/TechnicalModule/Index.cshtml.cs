using EPPMS.Application.DTOs.Application.Response;
using EPPMS.Application.DTOs.TechnicalModule;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.TechnicalModule
{
    public class IndexModel : PageModel
    {
        private readonly ITechnicalModuleService _technicalmoduleService;
        private readonly ILogger<IndexModel> _logger;
        private readonly ICurrentUserService _currentUserService;

        public IndexModel(ITechnicalModuleService technicalmoduleService, ILogger<IndexModel> logger, ICurrentUserService currentUserService    )
        {
            ArgumentNullException.ThrowIfNull(technicalmoduleService);
            ArgumentNullException.ThrowIfNull(logger);
            _technicalmoduleService = technicalmoduleService;
            _logger = logger;
            _currentUserService = currentUserService;
        }
        public List<TechnicalModuleDetailsDTO> TechnicalModule { get; private set; } = [];
        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            try
            {
                TechnicalModule = await _technicalmoduleService.GetTechnicalModulesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load features.");

                TempData["Error"] = ex.Message;

                TechnicalModule = [];
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int techmoduleid)
        {
            try
            {
                await _technicalmoduleService.DeleteTechnicalModuleAsync(techmoduleid, _currentUserService.MSID);
                TempData["Success"] = "Technical Module deleted successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete technical module.");
                TempData["Error"] = "Failed to delete technical module.";
                return RedirectToPage();
            }
        }
    }
}
