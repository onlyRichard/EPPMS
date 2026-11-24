using EPPMS.Application.DTOs.Dashboard;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Dashboard
{
    public sealed class IndexModel : PageModel
    {
        private readonly IDashboardService _dashboardService;
        public IndexModel(IDashboardService dashboardService)
        {
            ArgumentNullException.ThrowIfNull(dashboardService);
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
        {
            return Page();
        }

                                                                                             

        public async Task<JsonResult> OnGetDashboardDataAsync(CancellationToken cancellationToken)
        {
            DashboardDTO dashboard = await _dashboardService.GetDashboardAsync(cancellationToken);
            return new JsonResult(dashboard);
        }
    }
}