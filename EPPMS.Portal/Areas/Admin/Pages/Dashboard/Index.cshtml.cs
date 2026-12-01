using EPPMS.Application.DTOs.Dashboard;
using EPPMS.Application.DTOs.User;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Dashboard;

[Authorize]
public sealed class IndexModel : PageModel
{
    #region Fields
    private readonly IDashboardService _dashboardService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserService _userService;
    private readonly ILogger<IndexModel> _logger;
    #endregion

    #region Constructor
    public IndexModel(IDashboardService dashboardService, ICurrentUserService currentUserService, IUserService userService, ILogger<IndexModel> logger)
    {
        ArgumentNullException.ThrowIfNull(dashboardService);
        ArgumentNullException.ThrowIfNull(currentUserService);
        ArgumentNullException.ThrowIfNull(userService);
        ArgumentNullException.ThrowIfNull(logger);

        _dashboardService = dashboardService;
        _currentUserService = currentUserService;
        _userService = userService;
        _logger = logger;
    }
    #endregion

    #region Queries
    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SynchronizeCurrentUserAsync();
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize dashboard.");
            TempData["Error"] = "Unable to initialize dashboard.";
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<JsonResult> OnGetDashboardDataAsync(CancellationToken cancellationToken)
    {
        DashboardDTO dashboard = await _dashboardService.GetDashboardAsync(cancellationToken);
        return new JsonResult(dashboard);
    }
    #endregion

    #region User Synchronization
    private async Task SynchronizeCurrentUserAsync()
    {
        if (string.IsNullOrWhiteSpace(_currentUserService.MSID))
        {
            throw new InvalidOperationException("The authenticated user's MSID is unavailable.");
        }

        var existingUser = await _userService.GetUserDetailsAsync(_currentUserService.MSID);
        if (existingUser is not null)
        {
            return;
        }

        UserDTO user = GetUserDTO();
        await _userService.SynchronizeUserAsync(user, DateTime.Now, user.MSID);
    }

    private UserDTO GetUserDTO()
    {
        return new UserDTO
        {
            MSID = _currentUserService.MSID,
            EmailAddress = _currentUserService.Email,
            SecurityGroupMemberships = _currentUserService.Groups,
            DisplayName = _currentUserService.DisplayName
        };
    }
    #endregion
}