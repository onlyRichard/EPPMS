using EPPMS.Application.DTOs.Bug;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Bug
{
    public class IndexModel : PageModel
    {
        public List<BugDetailsDTO> Bug { get; private set; } = [];

        private readonly IBugService _bugService;
        private readonly ILogger<IndexModel> _logger;
        private readonly ICurrentUserService _currentUserService;

        public IndexModel(IBugService bugService, ILogger<IndexModel> logger, ICurrentUserService currentUserService    )
        {
            ArgumentNullException.ThrowIfNull(bugService);
            ArgumentNullException.ThrowIfNull(logger);
            _bugService = bugService;
            _logger = logger;
            _currentUserService = currentUserService;
        }
        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            try
            {
                Bug = await _bugService.GetBugsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load features.");

                TempData["Error"] = ex.Message;

                Bug = [];
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int bugid)
        {
            try
            {
                await _bugService.DeleteBugAsync(bugid, _currentUserService.MSID);
                TempData["Success"] = "Bug deleted successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete bug.");
                TempData["Error"] = "Failed to delete bug.";
                return RedirectToPage();
            }
        }
    }
}
