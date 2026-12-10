using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace EPPMS.Portal.Areas.Admin.Pages.Tasks
{
    [Authorize]
    public class IndexModel(ITaskService taskService, ILookupService lookupService, ICurrentUserService currentUserService, ILogger<IndexModel> logger) : PageModel
    {
        public List<TaskListItemDTO> Tasks { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Priorities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];

        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            Tasks = await taskService.GetTasksAsync();
            Priorities = await lookupService.GetPrioritiesAsync(cancellationToken);
            Statuses = (await lookupService.GetStatusesAsync(cancellationToken))
                .Where(x => x.Id is 6 or 2 or 7 or 5 or 4).OrderBy(x => x.Id switch { 6 => 1, 2 => 2, 7 => 3, 5 => 4, 4 => 5, _ => 6 }).ToList();
            Applications = await lookupService.GetApplicationAsync(cancellationToken);
        }

        public async Task<IActionResult> OnGetDetailsAsync(int taskId)
        {
            try { return new JsonResult(await taskService.GetTaskDetailsAsync(taskId)); }
            catch (Exception ex) { logger.LogError(ex, "Task details failed."); return StatusCode(404, new { message = "Unable to load task." }); }
        }

        public async Task<JsonResult> OnGetFeaturesAsync(int appId, CancellationToken cancellationToken) => new(await lookupService.GetFeatureAsync(appId, cancellationToken));
        public async Task<JsonResult> OnGetTechnicalModulesAsync(int appId, CancellationToken cancellationToken) => new(await lookupService.GetTechnicalModuleAsync(appId, cancellationToken));

        public async Task<IActionResult> OnPostCreateAsync(TaskCreateDTO request)
        {
            ModelState.Remove("request.CreatedBy");
            ModelState.Remove("CreatedBy");
            request.CreatedBy = currentUserService.MSID;
            return await ExecuteAsync(() => taskService.CreateTaskAsync(request));
        }

        public async Task<IActionResult> OnPostUpdateAsync(TaskUpdateDetailsDTO request)
        {
            ModelState.Remove("request.UpdatedBy");
            ModelState.Remove("UpdatedBy");
            request.UpdatedBy = currentUserService.MSID;
            return await ExecuteAsync(() => taskService.UpdateDetailsTaskAsync(request));
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(TaskUpdateDTO request)
        {
            ModelState.Remove("request.UpdatedBy");
            ModelState.Remove("UpdatedBy");
            request.UpdatedBy = currentUserService.MSID;
            return await ExecuteAsync(() => taskService.UpdateTaskAsync(request));
        }

        public async Task<IActionResult> OnPostDeleteAsync(int taskId) => await ExecuteAsync(() => taskService.DeleteTaskAsync(taskId, currentUserService.MSID));

        private async Task<IActionResult> ExecuteAsync(Func<Task<bool>> operation)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Please check the submitted fields." });
            try
            {
                if (!await operation()) return BadRequest(new { message = "The operation was not completed." });
                return new JsonResult(new { success = true });
            }
            catch (SqlException ex) when (ex.Number == 50139)
            {
                return BadRequest(new { message = "Assign To is required when the task is In Progress." });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Task operation failed.");
                return BadRequest(new { message = "Unable to save the change. Check the relationship, required dates and task status." });
            }
        }
    }
}
