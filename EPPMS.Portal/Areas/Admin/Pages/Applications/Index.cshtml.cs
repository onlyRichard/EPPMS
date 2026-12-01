using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Application.Response;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Applications;

[Authorize]
public class IndexModel : PageModel
{
    #region Fields
    private readonly IApplicationService _applicationService;
    private readonly ILookupService _lookupService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<IndexModel> _logger;
    #endregion

    #region Constructor
    public IndexModel(IApplicationService applicationService, ILogger<IndexModel> logger, ICurrentUserService currentUserService, ILookupService lookupService)
    {
        ArgumentNullException.ThrowIfNull(applicationService);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(currentUserService);
        ArgumentNullException.ThrowIfNull(lookupService);

        _applicationService = applicationService;
        _logger = logger;
        _currentUserService = currentUserService;
        _lookupService = lookupService;
    }
    #endregion

    #region Properties
    public List<ApplicationListResponseDTO> Applications { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> CurrentHealths { get; private set; } = [];
    #endregion

    #region Queries
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            Applications = await _applicationService.GetApplicationsAsync();
            CurrentHealths = await _lookupService.GetCurrentHealthsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load applications.");
            TempData["Error"] = "Unable to load applications.";
            Applications = [];
            CurrentHealths = [];
        }
    }

    public async Task<IActionResult> OnGetDetailsAsync(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid Application ID."
            });
        }

        try
        {
            ApplicationDetailsResponseDTO application = await _applicationService.GetApplicationDetailsAsync(id);
            return new JsonResult(new
            {
                application.AppId,
                application.ApplicationModule,
                application.Description,
                application.TechDetails,
                application.ProductionUrl,
                application.CurrentHealthId,
                application.Notes
            });
        }
        catch (NotFoundException)
        {
            return NotFound(new
            {
                message = "Application was not found."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve application {AppId}.", id);
            return new JsonResult(new
            {
                message = "Unable to retrieve application details."
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }
    #endregion

    #region Commands
    public async Task<IActionResult> OnPostCreateAsync([Bind(Prefix = "Application")] ApplicationCreateDTO application)
    {
        application.CreatedBy = _currentUserService.MSID;
        ModelState.Remove("Application.CreatedBy");

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(application.ApplicationModule) || string.IsNullOrWhiteSpace(application.TechDetails) || application.CurrentHealthId <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Please complete all required fields."
            });
        }

        try
        {
            bool result = await _applicationService.CreateApplicationAsync(application);
            if (!result)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Application could not be created."
                });
            }

            TempData["Success"] = "Application created successfully.";
            return new JsonResult(new
            {
                success = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create application.");
            return new JsonResult(new
            {
                success = false,
                message = "Unable to create application."
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync([Bind(Prefix = "Application")] ApplicationUpdateDTO application)
    {
        application.UpdatedBy = _currentUserService.MSID;
        ModelState.Remove("Application.UpdatedBy");

        if (!ModelState.IsValid || !int.TryParse(application.AppId, out int appId) || appId <= 0 || string.IsNullOrWhiteSpace(application.ApplicationModule) || string.IsNullOrWhiteSpace(application.TechDetails) || !int.TryParse(application.CurrentHealthId, out int healthId) || healthId <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Please complete all required fields."
            });
        }

        try
        {
            bool result = await _applicationService.UpdateApplicationAsync(application);
            if (!result)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Application could not be updated."
                });
            }

            TempData["Success"] = "Application updated successfully.";
            return new JsonResult(new
            {
                success = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update application {AppId}.", appId);
            return new JsonResult(new
            {
                success = false,
                message = "Unable to update application."
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int appId)
    {
        if (appId <= 0)
        {
            TempData["Error"] = "Invalid Application ID.";
            return RedirectToPage();
        }

        try
        {
            bool result = await _applicationService.DeleteApplicationAsync(appId, _currentUserService.MSID);
            if (!result)
            {
                TempData["Error"] = "Application could not be deleted.";
                return RedirectToPage();
            }

            TempData["Success"] = "Application deleted successfully.";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete application {AppId}.", appId);
            TempData["Error"] = "Failed to delete application.";
            return RedirectToPage();
        }
    }
    #endregion
}