using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Bug;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static EPPMS.Infrastructure.Data.StoredProcedureNames;

namespace EPPMS.Portal.Areas.Admin.Pages.Bug
{
    public class EditModel : PageModel
    {
        private readonly IBugService _bugService;
        private readonly ILookupService _lookupService;
        private readonly ICurrentUserService _currentUserService;
        public EditModel(IBugService bugService, ILookupService lookupService, ICurrentUserService currentUserService   )
        {
            _bugService = bugService;
            _lookupService = lookupService;
            _currentUserService = currentUserService;
        }

        [BindProperty]
        public BugUpdateDTO Bug { get; set; } = new();

        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Severities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> ReleaseStatuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> TestingStatuses { get; private set; } = [];


        public async Task<IActionResult> OnGetAsync(int id)
        {
            CancellationToken cancellationToken = new();
            await LoadLookupsAsync(cancellationToken);
            var bug = await _bugService.GetBugDetailsAsync(id); 

            if (bug == null)
            {
                return NotFound();
            }

            Bug.BugId = bug.BugId;
            Bug.AppId = bug.AppId;
            Bug.ApplicationModule = bug.ApplicationModule;
            Bug.BugTitle = bug.BugTitle;
            Bug.Description = bug.Description;
            Bug.NumberOfUsersImpacted = bug.NumberOfUsersImpacted;
            Bug.ReportedBy = bug.ReportedBy;
            Bug.ReportedDate = bug.ReportedDate;
            Bug.SeverityId = bug.SeverityId;
            Bug.Severity = bug.Severity;
            Bug.PriorityId = bug.PriorityId;
            Bug.Priority = bug.Priority;
            Bug.UserBusinessImpact = bug.UserBusinessImpact;
            Bug.ReproductionSteps = bug.ReproductionSteps;
            Bug.RootCause = bug.RootCause;
            Bug.AssignedTo = bug.AssignedTo;
            Bug.StatusId = bug.StatusId;
            Bug.Status = bug.Status;
            Bug.WorkaroundAvailable = bug.WorkaroundAvailable;
            Bug.StartDate = bug.StartDate;
            Bug.EndDate = bug.EndDate;
            Bug.ReleaseDate = bug.ReleaseDate;
            Bug.ReleaseStatusId = bug.ReleaseStatusId;
            Bug.ReleaseStatus = bug.ReleaseStatus;
            Bug.EstimatedEffort = bug.EstimatedEffort;
            Bug.ActualEffort = bug.ActualEffort;
            Bug.TestingStatusId = bug.TestingStatusId;
            Bug.TestingStatus = bug.TestingStatus;
            //Bug.ProductionDeploymentDate = bug.ProductionDeploymentDate;
            Bug.CommentsUpdates = bug.CommentsUpdates;
            Bug.BugTypeId = bug.BugTypeId;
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
                Bug.UpdatedBy = _currentUserService.MSID;
                var result = await _bugService.UpdateBugAsync(Bug);
                TempData["Success"] = "Bug updated successfully.";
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
            Applications = await _lookupService.GetApplicationAsync(cancellationToken);
            Severities = await _lookupService.GetSeveritiesAsync(cancellationToken);
            Priorities = await _lookupService.GetPrioritiesAsync(cancellationToken);
            Statuses = await _lookupService.GetStatusesAsync(cancellationToken);
            ReleaseStatuses = await _lookupService.GetReleaseStatusesAsync(cancellationToken);
            TestingStatuses = await _lookupService.GetTestingStatusesAsync(cancellationToken);
        }
    }
}
