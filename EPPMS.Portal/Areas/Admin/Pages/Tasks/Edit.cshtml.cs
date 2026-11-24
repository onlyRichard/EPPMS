using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly ITaskService _taskService;
        private readonly ILookupService _lookupService;
        private readonly ICurrentUserService _currentUserService;

        public EditModel(ITaskService taskService, ILookupService lookupService, ICurrentUserService currentUserService)
        {
            ArgumentNullException.ThrowIfNull(lookupService);
            _taskService = taskService;
            _lookupService = lookupService;
            _currentUserService = currentUserService;
        }

        [BindProperty]
        public TaskUpdateDetailsDTO Task { get; set; } = new();
        public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Feature { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> TechnicalModule { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Bug { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];

        public async Task<IActionResult> OnGetAsync(string id)
        {
            CancellationToken cancellationToken = new();

            await LoadLookupsAsync(cancellationToken);
            var task = await _taskService.GetTaskDetailsAsync(int.Parse(id));

            if (task == null)
            {
                return NotFound();
            }

            Task.TaskId = task.TaskId;
            Task.FeatureId = task.FeatureId;
            Task.TechModuleId = task.TechModuleId;
            Task.Title = task.Title;
            Task.Description = task.Description;
            Task.PriorityId = task.PriorityId;
            Task.StatusId = task.StatusId;
            Task.EstimatedStartDate = task.EstimatedStartDate;
            Task.EstimatedEndDate = task.EstimatedEndDate;
            Task.ActualStartDate = task.ActualStartDate;
            Task.ActualEndDate = task.ActualEndDate;
            Task.LatestUpdate = task.LatestUpdate;
            Task.Notes = task.Notes;
            Task.UpdatedBy = task.UpdatedBy;
            Task.AssignTo = task.AssignTo;
            Task.AppId = task.AppId;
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
                Task.UpdatedBy = _currentUserService.MSID;
                var result = await _taskService.UpdateDetailsTaskAsync(Task);
                TempData["Success"] = "Task updated successfully.";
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
            Feature = await _lookupService.GetFeatureAsync(cancellationToken);
            TechnicalModule = await _lookupService.GetTechnicalModuleAsync(cancellationToken);
            Bug = await _lookupService.GetBugAsync(cancellationToken);
            Applications = await _lookupService.GetApplicationAsync(cancellationToken);
        }
    }
}
