using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace EPPMS.Infrastructure.Repositories
{
    public class TaskRepository : BaseRepository, ITaskRepository
    {
        public TaskRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<TaskListItemDTO>> GetTasksAsync(int? taskId = null, int? featureId = null, int? techModuleId = null, int? priorityId = null, int? statusId = null, bool isActive = true, int? appId = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Get, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", featureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", techModuleId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", priorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));

            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            List<TaskListItemDTO> tasks = [];

            while (await reader.ReadAsync(cancellationToken))
            {
                tasks.Add(MapTaskListItem(reader));
            }

            return tasks;
        }

        public async Task<TaskDetailsDTO?> GetTaskByIdAsync(int taskId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));

            await using SqlDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);

            return await reader.ReadAsync(cancellationToken) ? MapTaskDetails(reader) : null;
        }

        #endregion

        #region Commands

        public async Task<bool> CreateAsync(TaskCreateDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Create, connection);
            command.CommandType = CommandType.StoredProcedure;

            AddCreateParameters(command, task);

            return await ExecuteSuccessAsync(command, cancellationToken);
        }

        public async Task<bool> UpdateAsync(TaskUpdateDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Update, connection);
            command.CommandType = CommandType.StoredProcedure;

            AddUpdateParameters(command, task);

            return await ExecuteSuccessAsync(command, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int taskId, string updatedBy, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));
            AddStringParameter(command, "@UpdatedBy", updatedBy, 32);

            return await ExecuteSuccessAsync(command, cancellationToken);
        }

        public async Task<bool> UpdateDetailsAsync(TaskUpdateDetailsDTO task, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(task);
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.UpdateDetails, connection);
            command.CommandType = CommandType.StoredProcedure;

            AddUpdateDetailsParameters(command, task);

            return await ExecuteSuccessAsync(command, cancellationToken);
        }

        #endregion

        #region Parameter Configuration

        private static void AddCreateParameters(SqlCommand command, TaskCreateDTO task)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", task.FeatureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", task.TechModuleId, SqlDbType.Int));
            AddStringParameter(command, "@Title", task.Title, 250);
            AddStringParameter(command, "@Description", task.Description, -1);
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", task.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", task.StatusId, SqlDbType.Int));
            AddStringParameter(command, "@AssignTo", task.AssignTo, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedStartDate", task.EstimatedStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEndDate", task.EstimatedEndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate", task.ActualStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate", task.ActualEndDate, SqlDbType.Date));
            AddStringParameter(command, "@Notes", task.Notes, -1);
            AddStringParameter(command, "@CreatedBy", task.CreatedBy, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", task.AppId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsManualBackendCorrection", task.IsManualBackendCorrection, SqlDbType.Bit));
        }

        private static void AddUpdateParameters(SqlCommand command, TaskUpdateDTO task)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", task.TaskId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", task.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate", task.ActualStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate", task.ActualEndDate, SqlDbType.Date));
            AddStringParameter(command, "@UpdatedBy", task.UpdatedBy, 32);
        }

        private static void AddUpdateDetailsParameters(SqlCommand command, TaskUpdateDetailsDTO task)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", task.TaskId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", task.FeatureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", task.TechModuleId, SqlDbType.Int));
            AddStringParameter(command, "@Title", task.Title, 250);
            AddStringParameter(command, "@Description", task.Description, -1);
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", task.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", task.StatusId, SqlDbType.Int));
            AddStringParameter(command, "@AssignTo", task.AssignTo, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedStartDate", task.EstimatedStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEndDate", task.EstimatedEndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate", task.ActualStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate", task.ActualEndDate, SqlDbType.Date));
            AddStringParameter(command, "@Notes", task.Notes, -1);
            AddStringParameter(command, "@UpdatedBy", task.UpdatedBy, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", task.AppId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsManualBackendCorrection", task.IsManualBackendCorrection, SqlDbType.Bit));
        }

        private static void AddStringParameter(SqlCommand command, string name, string? value, int size)
        {
            if (size > 0 && value is not null && value.Length > size)
                throw new ArgumentException($"{name} cannot exceed {size} characters.", name);

            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.NVarChar, size);
            parameter.Value = (object?)value ?? DBNull.Value;
        }

        #endregion

        #region Mapping

        private static TaskListItemDTO MapTaskListItem(SqlDataReader reader)
        {
            return new TaskListItemDTO
            {
                TaskId = ReadString(reader, "TaskId"),
                FeatureId = ReadString(reader, "FeatureId"),
                FeatureTitle = ReadString(reader, "FeatureTitle"),
                TechModuleId = ReadString(reader, "TechModuleId"),
                TechModule = ReadString(reader, "TechModule"),
                AppId = ReadString(reader, "AppId"),
                Application = ReadString(reader, "Application"),
                Title = ReadString(reader, "Title"),
                IsManualBackendCorrection = reader.GetBoolean(reader.GetOrdinal("IsManualBackendCorrection")),
                Description = ReadString(reader, "Description"),
                Source = ReadString(reader, "Source"),
                PriorityId = ReadNullableInt32(reader, "PriorityId"),
                Priority = ReadString(reader, "Priority"),
                StatusId = ReadNullableInt32(reader, "StatusId"),
                Status = ReadString(reader, "Status"),
                AssignTo = ReadString(reader, "AssignTo"),
                ActualStartDate = ReadString(reader, "ActualStartDate"),
                ActualEndDate = ReadString(reader, "ActualEndDate")
            };
        }

        private static TaskDetailsDTO MapTaskDetails(SqlDataReader reader)
        {
            return new TaskDetailsDTO
            {
                TaskId = ReadString(reader, "TaskId"),
                FeatureId = ReadString(reader, "FeatureId"),
                FeatureTitle = ReadString(reader, "FeatureTitle"),
                TechModuleId = ReadString(reader, "TechModuleId"),
                TechModule = ReadString(reader, "TechModule"),
                AppId = ReadString(reader, "AppId"),
                Application = ReadString(reader, "Application"),
                Title = ReadString(reader, "Title"),
                IsManualBackendCorrection = reader.GetBoolean(reader.GetOrdinal("IsManualBackendCorrection")),
                Description = ReadString(reader, "Description"),
                PriorityId = ReadNullableInt32(reader, "PriorityId"),
                Priority = ReadString(reader, "Priority"),
                StatusId = ReadNullableInt32(reader, "StatusId"),
                Status = ReadString(reader, "Status"),
                AssignTo = ReadString(reader, "AssignTo"),
                EstimatedStartDate = ReadString(reader, "EstimatedStartDate"),
                EstimatedEndDate = ReadString(reader, "EstimatedEndDate"),
                ActualStartDate = ReadString(reader, "ActualStartDate"),
                ActualEndDate = ReadString(reader, "ActualEndDate"),
                Notes = ReadString(reader, "Notes")
            };
        }

        private static string ReadString(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        private static int? ReadNullableInt32(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
        }

        #endregion

        #region Helpers

        private static async Task<bool> ExecuteSuccessAsync(SqlCommand command, CancellationToken cancellationToken)
        {
            object? result = await command.ExecuteScalarAsync(cancellationToken);

            if (result is bool success)
                return success;

            throw new InvalidOperationException($"Stored procedure '{command.CommandText}' returned an invalid success response.");
        }

        #endregion
    }
}