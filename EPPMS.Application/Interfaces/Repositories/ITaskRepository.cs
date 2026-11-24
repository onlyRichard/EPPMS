using EPPMS.Application.DTOs.Task;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface ITaskRepository
    {
        Task<List<TaskDetailsDTO>> GetTasksAsync(int? taskId = null,int? featureId = null,int? techModuleId = null,int? priorityId = null,int? statusId = null,bool isActive = true);
        Task<TaskDetailsDTO?> GetTaskByIdAsync(int taskId);
        Task<bool> CreateAsync(TaskCreateDTO task);
        Task<bool> UpdateAsync(TaskUpdateDTO task);
        Task<bool> DeleteAsync(int taskId, string updatedBy);
        Task<bool> UpdateDetailsAsync(TaskUpdateDetailsDTO task);
    }
}
