using EPPMS.Application.DTOs.Task;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ITaskService
    {
        #region Queries

        Task<List<TaskDetailsDTO>> GetTasksAsync(int? taskId = null,int? featureId = null,int? techModuleId = null,int? priorityId = null, int? statusId = null, bool isActive = true);
        Task<TaskDetailsDTO> GetTaskDetailsAsync(int taskId);
        #endregion

        #region Commands
        Task<bool> CreateTaskAsync(TaskCreateDTO task);
        Task<bool> UpdateTaskAsync(TaskUpdateDTO task);
        Task<bool> UpdateDetailsTaskAsync(TaskUpdateDetailsDTO task);
        Task<bool> DeleteTaskAsync(int taskId, string updatedBy);
        #endregion
    }
}