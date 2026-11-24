using EPPMS.Application.DTOs.Application.Response;
using EPPMS.Application.DTOs.User;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;


namespace EPPMS.Portal.Areas.Admin.Pages.Applications;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IApplicationService _applicationService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<IndexModel> _logger;
   

    public IndexModel(IApplicationService applicationService, ILogger<IndexModel> logger, ICurrentUserService currentUserService, IUserService userService, IHttpContextAccessor httpContextAccessor)
    {
        ArgumentNullException.ThrowIfNull(applicationService);
        ArgumentNullException.ThrowIfNull(logger);
        _applicationService = applicationService; 
        _currentUserService = currentUserService;
        _userService = userService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public List<ApplicationListResponseDTO> Applications { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {

        var userDTO = GetUserDTO();
        var usercount =  _userService.GetUserDetailsAsync(_currentUserService.MSID).Result;
        if (usercount == null)
        {
           var result = await _userService.SynchronizeUserAsync(userDTO, DateTime.Now, userDTO.MSID);
        }
        try
        {
            Applications = await _applicationService.GetApplicationsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load applications.");

            TempData["Error"] = ex.Message;

            Applications = [];
        }
        
    }

    public async Task<IActionResult> OnPostDeleteAsync(int appId)
    {
        try
        {
            await _applicationService.DeleteApplicationAsync(appId, _currentUserService.MSID);
            TempData["Success"] = "Application deleted successfully.";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to delete application.");
            TempData["Error"] = "Failed to delete application.";
            return RedirectToPage();
        }
    }

    private UserDTO GetUserDTO()
    {
        UserDTO currentuser = new UserDTO();

        currentuser.MSID = _currentUserService.MSID;
        currentuser.EmailAddress = _currentUserService.Email;
        currentuser.SecurityGroupMemberships = _currentUserService.Groups;
        currentuser.DisplayName = _currentUserService.DisplayName;
        return currentuser;
    } 
}