using EPPMS.Application.DTOs.Feature;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Features;

public class EditModel : PageModel
{
    private readonly ILookupService _lookupService;
    private readonly IFeatureService _featureService;
    private readonly ICurrentUserService _currentUserService;

    public EditModel(ILookupService lookupService, IFeatureService featureService, ICurrentUserService currentUserService)
    {
        ArgumentNullException.ThrowIfNull(lookupService);

        _lookupService = lookupService;
        _featureService = featureService;
        _currentUserService = currentUserService;
    }

    [BindProperty]
    public FeatureUpdateDTO Feature { get; set; } = new();
    public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> RequestTypes { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Complexities { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> Requesters { get; private set; } = [];
    public IReadOnlyList<LookupResponseDTO> ApprovalStatus { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        CancellationToken cancellationToken = new ();    
        await LoadLookupsAsync(cancellationToken);
        var feature = await _featureService.GetFeatureDetailsAsync(id);
        if (feature is null)
        {
            return NotFound();
        }

        Feature = new FeatureUpdateDTO
        {
            FeatureId = feature.FeatureId,
            AppId = feature.AppId,
            Title = feature.Title,
            RequestTypeId = feature.RequestTypeId,
            Description = feature.Description,
            BusinessNeed = feature.BusinessNeed,
            InitialTechAssessment = feature.InitialTechAssessment,
            RequestedBy = feature.RequestedBy,
            DateRaised = feature.DateRaised,
            PriorityId = feature.PriorityId,
            UsersImpacted = feature.UsersImpacted,
            ApprovalStatusId = feature.ApprovalStatusId,
            ApproveBy = feature.ApproveBy,
            ExpectedValue = feature.ExpectedValue,
            LinksNotes = feature.LinksNotes,
            StatusId = feature.StatusId,
            TargetRelease = feature.TargetRelease
        };
        return Page();
    }                                                                

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(cancellationToken);
            return Page();
        }



        try
        {
            Feature.UpdatedBy = _currentUserService.MSID;
            var result = await _featureService.UpdateFeatureAsync(Feature);
            TempData["Success"] = "Feature updated successfully.";
            return RedirectToPage("./Index");
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
            await LoadLookupsAsync(cancellationToken);
            return Page();
        }
    }

    private async Task LoadLookupsAsync(CancellationToken cancellationToken)
    {
        Applications = await _lookupService.GetApplicationAsync(cancellationToken);
        RequestTypes = await _lookupService.GetRequestTypesAsync(cancellationToken);
        Priorities = await _lookupService.GetPrioritiesAsync(cancellationToken);
        Complexities = await _lookupService.GetComplexitiesAsync(cancellationToken);
        Statuses = await _lookupService.GetStatusesAsync(cancellationToken);
        ApprovalStatus = await _lookupService.GetApprovalStatusAsync(cancellationToken);
    }
}