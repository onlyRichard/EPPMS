
using EPPMS.Application.DTOs.Application.Response;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.DTOs.TechnicalModule;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace EPPMS.Portal.Areas.Admin.Pages.TechnicalModule
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ITechnicalModuleService _technicalModuleService;
        private readonly ILookupService _lookupService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ITechnicalModuleService technicalModuleService, ILookupService lookupService, ICurrentUserService currentUserService, ILogger<IndexModel> logger)
        {
            ArgumentNullException.ThrowIfNull(technicalModuleService);
            ArgumentNullException.ThrowIfNull(lookupService);
            ArgumentNullException.ThrowIfNull(currentUserService);
            ArgumentNullException.ThrowIfNull(logger);
            _technicalModuleService = technicalModuleService;
            _lookupService = lookupService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        #region Properties
        public List<TechnicalModuleListResponseDTO> TechnicalModule { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> TechnologyAreas { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public string CurrentUserMsid => GetCurrentUserMsid() ?? string.Empty;
        #endregion

        #region Queries
        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            try
            {
                TechnicalModule = await _technicalModuleService.GetTechnicalModulesAsync(cancellationToken: cancellationToken);
                await LoadLookupsAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load Technical Modules.");
                TempData["Error"] = "Failed to load Technical Modules.";
                TechnicalModule = [];
            }
        }

        public async Task<IActionResult> OnGetDetailsAsync(int id, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return Failure("Invalid Technical Module ID.", 400);
            }
            try
            {
                var technicalModule = await _technicalModuleService.GetTechnicalModuleDetailsAsync(id, cancellationToken);
                if (technicalModule is null)
                {
                    return Failure("Technical Module was not found.", 404);
                }
                return new JsonResult(new
                {
                    techModuleId = technicalModule.TechModuleId,
                    techModule = technicalModule.TechModule,
                    applicationId = technicalModule.ApplicationId,
                    technologyAreaId = technicalModule.TechnologyAreaId,
                    description = technicalModule.Description,
                    priorityId = technicalModule.PriorityId,
                    createdBy = technicalModule.CreatedBy,
                    approveBy = technicalModule.ApproveBy,
                    statusId = technicalModule.StatusId,
                    targetStartDate = FormatDate(technicalModule.TargetStartDate),
                    actualStart = FormatDate(technicalModule.ActualStart),
                    targetCompletion = FormatDate(technicalModule.TargetCompletion),
                    actualCompletion = FormatDate(technicalModule.ActualCompletion),
                    notes = technicalModule.Notes,
                    updatedDateTime = technicalModule.UpdatedDateTime
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NotFoundException)
            {
                return Failure("Technical Module was not found.", 404);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Technical Module {TechModuleId}.", id);
                return Failure("Failed to retrieve Technical Module details.", 500);
            }
        }
        #endregion

        #region Commands
        public async Task<IActionResult> OnPostCreateAsync([Bind(Prefix = "TechnicalModule")] TechnicalModuleCreateDTO technicalModule, CancellationToken cancellationToken)
        {
            var msid = GetCurrentUserMsid();
            if (msid is null)
            {
                return Failure("Unable to identify the current user.", 403);
            }
            technicalModule.CreatedBy = msid;
            ModelState.Remove("TechnicalModule.CreatedBy");
            if (!ModelState.IsValid)
            {
                return ValidationFailure();
            }
            try
            {
                var result = await _technicalModuleService.CreateTechnicalModuleAsync(technicalModule, cancellationToken);
                if (!result)
                {
                    return Failure("Unable to create the Technical Module.", 409);
                }
                const string message = "Technical Module created successfully.";
                TempData["Success"] = message;
                return new JsonResult(new { success = true, message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Technical Module.");
                return Failure("An error occurred while creating the Technical Module.", 500);
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync([Bind(Prefix = "TechnicalModule")] TechnicalModuleUpdateDTO technicalModule, CancellationToken cancellationToken)
        {
            var msid = GetCurrentUserMsid();
            if (msid is null)
            {
                return Failure("Unable to identify the current user.", 403);
            }
            technicalModule.UpdatedBy = msid;
            ModelState.Remove("TechnicalModule.UpdatedBy");
            ValidatePositiveId("TechnicalModule.TechModuleId", technicalModule.TechModuleId, "Invalid Technical Module ID.");
            ValidatePositiveId("TechnicalModule.ApplicationId", technicalModule.ApplicationId, "Select a valid Application.");
            ValidatePositiveId("TechnicalModule.PriorityId", technicalModule.PriorityId, "Select a valid Priority.");
            ValidatePositiveId("TechnicalModule.StatusId", technicalModule.StatusId, "Select a valid Status.");
            if (!string.IsNullOrWhiteSpace(technicalModule.TechnologyAreaId))
            {
                ValidatePositiveId("TechnicalModule.TechnologyAreaId", technicalModule.TechnologyAreaId, "Select a valid Technology Area.");
            }
            if (!ModelState.IsValid)
            {
                return ValidationFailure();
            }
            try
            {
                var result = await _technicalModuleService.UpdateTechnicalModuleAsync(technicalModule, cancellationToken);
                if (!result)
                {
                    return Failure("Unable to update the Technical Module.", 409);
                }
                const string message = "Technical Module updated successfully.";
                TempData["Success"] = message;
                return new JsonResult(new { success = true, message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NotFoundException)
            {
                return Failure("Technical Module was not found.", 404);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update Technical Module {TechModuleId}.", technicalModule.TechModuleId);
                return Failure("An error occurred while updating the Technical Module.", 500);
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int techmoduleId, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || techmoduleId <= 0)
            {
                TempData["Error"] = "Invalid Technical Module ID.";
                return RedirectToPage();
            }
            var msid = GetCurrentUserMsid();
            if (msid is null)
            {
                TempData["Error"] = "Unable to identify the current user.";
                return RedirectToPage();
            }
            try
            {
                var result = await _technicalModuleService.DeleteTechnicalModuleAsync(techmoduleId, msid, cancellationToken);
                if (!result)
                {
                    TempData["Error"] = "Unable to delete the Technical Module.";
                    return RedirectToPage();
                }
                TempData["Success"] = "Technical Module deleted successfully.";
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "Technical Module was not found.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete Technical Module {TechModuleId}.", techmoduleId);
                TempData["Error"] = "Failed to delete the Technical Module.";
            }
            return RedirectToPage();
        }
        #endregion

        #region Lookups
        private async Task LoadLookupsAsync(CancellationToken cancellationToken)
        {
            Applications = await _lookupService.GetApplicationAsync(cancellationToken);
            TechnologyAreas = await _lookupService.GetTechnologyAreasAsync(cancellationToken);
            Priorities = await _lookupService.GetPrioritiesAsync(cancellationToken);
            Statuses = await _lookupService.GetStatusesAsync(cancellationToken);
        }
        #endregion

        #region Validation and Response Helpers
        private string? GetCurrentUserMsid()
        {
            var msid = _currentUserService.MSID?.Trim();
            return string.IsNullOrWhiteSpace(msid) || msid.Length > 32 ? null : msid;
        }

        private void ValidatePositiveId(string key, string? value, string message)
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
            {
                if (!ModelState.TryGetValue(key, out var entry) || entry.Errors.Count == 0)
                {
                    ModelState.AddModelError(key, message);
                }
            }
        }

        private JsonResult ValidationFailure()
        {
            var errors = ModelState.Where(x => x.Value is not null && x.Value.Errors.Count > 0)
                .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Invalid value." : error.ErrorMessage).ToArray());
            return new JsonResult(new { success = false, message = "Please correct the highlighted fields.", errors }) { StatusCode = 400 };
        }

        private static JsonResult Failure(string message, int statusCode)
        {
            return new JsonResult(new { success = false, message }) { StatusCode = statusCode };
        }

        private static string FormatDate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            if (DateTime.TryParse(value, out date))
            {
                return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }
        #endregion
    }
}
