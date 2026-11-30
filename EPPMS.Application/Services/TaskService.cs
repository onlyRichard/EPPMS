using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EPPMS.Application.Services
{
    public sealed class TaskService : ITaskService
    {
        #region Fields

        private readonly ITaskRepository _taskRepository;

        #endregion

        #region Constructor

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
        }

        #endregion

        #region Queries

        public Task<List<TaskListItemDTO>> GetTasksAsync(int? taskId = null, int? featureId = null, int? techModuleId = null, int? priorityId = null, int? statusId = null, bool isActive = true, int? appId = null, CancellationToken cancellationToken = default)
        {
            return _taskRepository.GetTasksAsync(taskId, featureId, techModuleId, priorityId, statusId, isActive, appId, cancellationToken);
        }

        public async Task<TaskDetailsDTO> GetTaskDetailsAsync(int taskId, CancellationToken cancellationToken = default)
        {
            TaskDetailsDTO? task = await _taskRepository.GetTaskByIdAsync(taskId, cancellationToken);

            return task ?? throw new NotFoundException($"Task '{taskId}' was not found.");
        }

        #endregion

        #region Commands

        public Task<bool> CreateTaskAsync(TaskCreateDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            return _taskRepository.CreateAsync(task, cancellationToken);
        }

        public Task<bool> UpdateTaskAsync(TaskUpdateDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            return _taskRepository.UpdateAsync(task, cancellationToken);
        }

        public Task<bool> UpdateDetailsTaskAsync(TaskUpdateDetailsDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            return _taskRepository.UpdateDetailsAsync(task, cancellationToken);
        }

        public Task<bool> DeleteTaskAsync(int taskId, string updatedBy, CancellationToken cancellationToken = default)
        {
            return _taskRepository.DeleteAsync(taskId, updatedBy, cancellationToken);
        }

        #endregion
    }
}