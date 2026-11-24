using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.DTOs.TechnicalModule;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static EPPMS.Infrastructure.Data.StoredProcedureNames;

namespace EPPMS.Portal.Areas.Admin.Pages.TechnicalModule
{
    public class EditModel : PageModel
    {
        private readonly ITechnicalModuleService _technicalModuleService;
        private readonly ILookupService _lookupService;
        private readonly ICurrentUserService _currentUserService;
        public EditModel(ITechnicalModuleService technicalModuleService, ILookupService lookupService, ICurrentUserService currentUserService   )
        {
            _technicalModuleService = technicalModuleService;
            _lookupService = lookupService;
            _currentUserService = currentUserService;
        }

        [BindProperty]
        public TechnicalModuleUpdateDTO TechnicalModule { get; set; } = new();
        public IReadOnlyList<LookupResponseDTO> RequestTypes { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> TechnologyAreas { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> ApprovalStatus { get; set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];

        public async Task<IActionResult> OnGetAsync(int id)
        {
            CancellationToken cancellationToken = new();
            await LoadLookupsAsync(cancellationToken);
            var technicalmodule = await _technicalModuleService.GetTechnicalModuleDetailsAsync(id);

            if (technicalmodule == null)
            {
                return NotFound();
            }

            TechnicalModule.TechModuleId = technicalmodule.TechModuleId;
            TechnicalModule.TechModule = technicalmodule.TechModule;
            TechnicalModule.TechnologyAreaId = technicalmodule.TechnologyAreaId;

            TechnicalModule.PriorityId = technicalmodule.PriorityId;
            TechnicalModule.StatusId = technicalmodule.StatusId;

            TechnicalModule.ApprovalStatus = technicalmodule.ApprovalStatusId;
            TechnicalModule.ApproveBy = technicalmodule.ApproveBy;

            TechnicalModule.Description = technicalmodule.Description;
            //TechnicalModule.Reason = technicalmodule.Reason;
            TechnicalModule.LatestUpdate = technicalmodule.LatestUpdate;
            TechnicalModule.Notes = technicalmodule.Notes;

            TechnicalModule.PlannedStart = technicalmodule.PlannedStart;
            TechnicalModule.TargetCompletion = technicalmodule.TargetCompletion;

            TechnicalModule.ActualStart = technicalmodule.ActualStart;
            TechnicalModule.ActualCompletion = technicalmodule.ActualCompletion;

            //TechnicalModule.EstimatedEffort = technicalmodule.EstimatedEffort;
            TechnicalModule.ActualEffort = technicalmodule.ActualEffort;
            TechnicalModule.ApplicationId = technicalmodule.ApplicationId;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
        {
            //if (!ModelState.IsValid)
            //{
                
            //    return Page();
            //}
            await LoadLookupsAsync(cancellationToken);
            try
            {
                TechnicalModule.UpdatedBy = _currentUserService.MSID;
                var result = await _technicalModuleService.UpdateTechnicalModuleAsync(TechnicalModule);
                TempData["Success"] = "Technical module updated successfully.";
                return RedirectToPage("./Index");
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                await LoadLookupsAsync(cancellationToken);
                return Page();
            }
        }

        private async System.Threading.Tasks.Task LoadLookupsAsync(CancellationToken cancellationToken)
        {
            Priorities = await _lookupService.GetPrioritiesAsync(cancellationToken);
            Statuses = await _lookupService.GetStatusesAsync(cancellationToken);
            TechnologyAreas = await _lookupService.GetTechnologyAreasAsync(cancellationToken);
            ApprovalStatus = await _lookupService.GetApprovalStatusAsync(cancellationToken);
            Applications = await _lookupService.GetApplicationAsync(cancellationToken);
        }
    }
}
