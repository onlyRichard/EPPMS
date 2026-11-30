using EPPMS.Application.DTOs.Task;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ITaskService
    {
        #region Queries

        Task<List<TaskListItemDTO>> GetTasksAsync(int? taskId = null, int? featureId = null, int? techModuleId = null, int? priorityId = null, int? statusId = null, bool isActive = true, int? appId = null, CancellationToken cancellationToken = default);
        Task<TaskDetailsDTO> GetTaskDetailsAsync(int taskId, CancellationToken cancellationToken = default);

        #endregion

        #region Commands

        Task<bool> CreateTaskAsync(TaskCreateDTO task, CancellationToken cancellationToken = default);
        Task<bool> UpdateTaskAsync(TaskUpdateDTO task, CancellationToken cancellationToken = default);
        Task<bool> UpdateDetailsTaskAsync(TaskUpdateDetailsDTO task, CancellationToken cancellationToken = default);
        Task<bool> DeleteTaskAsync(int taskId, string updatedBy, CancellationToken cancellationToken = default);

        #endregion
    }
}