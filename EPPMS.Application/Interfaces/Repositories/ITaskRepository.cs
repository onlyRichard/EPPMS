using EPPMS.Application.DTOs.Task;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface ITaskRepository
    {
        Task<List<TaskListItemDTO>> GetTasksAsync(int? taskId = null, int? featureId = null, int? techModuleId = null, int? priorityId = null, int? statusId = null, bool isActive = true, int? appId = null, CancellationToken cancellationToken = default);
        Task<TaskDetailsDTO?> GetTaskByIdAsync(int taskId, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(TaskCreateDTO task, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(TaskUpdateDTO task, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int taskId, string updatedBy, CancellationToken cancellationToken = default);
        Task<bool> UpdateDetailsAsync(TaskUpdateDetailsDTO task, CancellationToken cancellationToken = default);
    }
}