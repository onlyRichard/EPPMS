using EPPMS.Application.DTOs.Feature;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace EPPMS.Portal.Areas.Admin.Pages.Features;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IFeatureService _featureService;
    private readonly ILookupService _lookupService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IFeatureService featureService, ILookupService lookupService,
        ICurrentUserService currentUserService, ILogger<IndexModel> logger)
    {
        _featureService = featureService ?? throw new ArgumentNullException(nameof(featureService));
        _lookupService = lookupService ?? throw new ArgumentNullException(nameof(lookupService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public List<FeatureListResponseDTO> Features { get; private set; } = [];
    public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> RequestTypes { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> ApprovalStatus { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            Features = await _featureService.GetFeaturesAsync();
            await LoadLookupsAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load features or lookups.");
            TempData["Error"] = "Failed to load features or lookup values.";
        }
    }

    public async Task<IActionResult> OnGetDetailsAsync(int id)
    {
        if (!ModelState.IsValid || id <= 0)
            return Failure(400, "A valid feature ID is required.");
        try
        {
            var item = await _featureService.GetFeatureDetailsAsync(id);
            if (item is null) return Failure(404, "Feature not found.");
            return new JsonResult(new
            {
                item.FeatureId,
                item.AppId,
                item.Title,
                item.RequestTypeId,
                item.Description,
                item.RequestedBy,
                item.CommunicatedBy,
                DateRaised = FormatDate(item.DateRaised),
                item.PriorityId,
                item.ApprovalStatusId,
                item.StatusId,
                StartDate = FormatDate(item.StartDate),
                EndDate = FormatDate(item.EndDate),
                TargetRelease = FormatDate(item.TargetRelease),
                item.LinksNotes
            });
        }
        catch (NotFoundException) { return Failure(404, "Feature not found."); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load feature {FeatureId}.", id);
            return Failure(500, "Unable to load feature details.");
        }
    }

    public async Task<IActionResult> OnPostCreateAsync([Bind(Prefix = "Feature")] FeatureCreateDTO feature)
    {
        var msid = _currentUserService.MSID;
        if (string.IsNullOrWhiteSpace(msid) || msid.Length > 32)
            return Failure(403, "A valid current user is required.");

        feature.CreatedBy = msid;
        ModelState.Remove("Feature.CreatedBy");
        if (!ModelState.IsValid)
            return ValidationFailure();

        try
        {
            if (!await _featureService.CreateFeatureAsync(feature))
                return Failure(409, "Unable to create feature.");

            TempData["Success"] = "Feature created successfully.";
            return new JsonResult(new
            {
                success = true,
                message = "Feature created successfully."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create feature.");
            return Failure(500, "Unable to create feature.");
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync([Bind(Prefix = "Feature")] FeatureUpdateDTO feature)
    {
        var msid = _currentUserService.MSID;
        if (string.IsNullOrWhiteSpace(msid) || msid.Length > 32)
            return Failure(403, "A valid current user is required.");
        feature.UpdatedBy = msid;
        ModelState.Remove("Feature.UpdatedBy");
        ValidateId(nameof(feature.FeatureId), feature.FeatureId);
        ValidateId(nameof(feature.AppId), feature.AppId);
        ValidateId(nameof(feature.RequestTypeId), feature.RequestTypeId);
        ValidateId(nameof(feature.PriorityId), feature.PriorityId);
        ValidateId(nameof(feature.ApprovalStatusId), feature.ApprovalStatusId);
        ValidateId(nameof(feature.StatusId), feature.StatusId);

        if (!ModelState.IsValid)
            return ValidationFailure();

        try
        {
            if (!await _featureService.UpdateFeatureAsync(feature))
                return Failure(409, "Unable to update feature.");

            TempData["Success"] = "Feature updated successfully.";
            return new JsonResult(new
            {
                success = true,
                message = "Feature updated successfully."
            });
        }
        catch (NotFoundException)
        {
            return Failure(404, "Feature not found.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update feature {FeatureId}.", feature.FeatureId);
            return Failure(500, "Unable to update feature.");
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int featureId)
    {
        var msid = _currentUserService.MSID;
        if (!ModelState.IsValid || featureId <= 0 || string.IsNullOrWhiteSpace(msid) || msid.Length > 32)
        {
            TempData["Error"] = "A valid feature ID and current user are required.";
            return RedirectToPage();
        }
        try
        {
            if (await _featureService.DeleteFeatureAsync(featureId, msid))
                TempData["Success"] = "Feature deleted successfully.";
            else
                TempData["Error"] = "Unable to delete feature.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete feature {FeatureId}.", featureId);
            TempData["Error"] = "Unable to delete feature.";
        }
        return RedirectToPage();
    }

    private async Task LoadLookupsAsync(CancellationToken cancellationToken)
    {
        Applications = await _lookupService.GetApplicationAsync(cancellationToken);
        RequestTypes = await _lookupService.GetRequestTypesAsync(cancellationToken);
        Priorities = await _lookupService.GetPrioritiesAsync(cancellationToken);
        ApprovalStatus = await _lookupService.GetApprovalStatusAsync(cancellationToken);
        Statuses = await _lookupService.GetStatusesAsync(cancellationToken);
    }

    private void ValidateId(string name, string? value)
    {
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
            ModelState.AddModelError($"Feature.{name}", "Select a valid identifier.");
    }

    private IActionResult ValidationFailure()
    {
        var errors = ModelState.Where(entry => entry.Value is not null && entry.Value.Errors.Count > 0).ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(error =>
                string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Invalid value." : error.ErrorMessage).ToArray());
        return new JsonResult(new { success = false, message = "Please review the required fields.", errors })
        { StatusCode = 400 };
    }

    private static JsonResult Failure(int status, string message) => new(new { success = false, message }) { StatusCode = status };

    private static string FormatDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        throw new FormatException("Invalid feature date returned by the service.");
    }
}
