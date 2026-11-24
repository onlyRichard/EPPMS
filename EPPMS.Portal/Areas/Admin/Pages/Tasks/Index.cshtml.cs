using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Interfaces.Services;
using EPPMS.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly ITaskService _taskService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ITaskService taskService, ILogger<IndexModel> logger, ICurrentUserService currentUserService  )
        {
            ArgumentNullException.ThrowIfNull(taskService);
            ArgumentNullException.ThrowIfNull(logger);

            _taskService = taskService;
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public List<TaskDetailsDTO> Tasks { get; private set; } = [];
        public List<TaskListItemDTO> TaskList { get; private set; } = [];

        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            try
            {
                Tasks = await _taskService.GetTasksAsync();

                TaskList = Tasks.Select(task => new TaskListItemDTO
                {
                     TaskId = task.TaskId,
                     FeatureId = task.FeatureId,
                     TechnicalId = task.TechModuleId,
                     Application = task.Application,
                     Title = task.Title,
                     Description = task.Description,
                     Priority = task.Priority,
                     Status = task.Status,
                     Source = task switch
                     {
                         _ when !string.IsNullOrWhiteSpace(task.FeatureId) => "Feature",
                         _ when !string.IsNullOrWhiteSpace(task.TechModuleId) => "Technical Module",
                         _ when !string.IsNullOrWhiteSpace(task.BugId) => "Bug",
                         _ => "Unknown"
                      }
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load tasks.");
                TempData["Error"] = ex.Message;
                Tasks = [];
            }
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(TaskUpdateDTO request, CancellationToken cancellationToken)
        {
            try
            {
                request.UpdatedBy = _currentUserService.MSID;
                request.LatestUpdate = _currentUserService.MSID;    
                await _taskService.UpdateTaskAsync(request);
                TempData["Success"] = "Task updated successfully";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Task update failed";
                return RedirectToPage("./Index");
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int taskid)
        {
            try
            {
                await _taskService.DeleteTaskAsync(taskid, _currentUserService.MSID);
                TempData["Success"] = "Task deleted successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete task.");
                TempData["Error"] = "Failed to delete task.";
                return RedirectToPage();
            }
        }
    }
}