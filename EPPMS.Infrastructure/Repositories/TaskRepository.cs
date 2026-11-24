using EPPMS.Application.DTOs.Task;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EPPMS.Infrastructure.Repositories
{
    public class TaskRepository : BaseRepository, ITaskRepository
    {
        public TaskRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<TaskDetailsDTO>> GetTasksAsync(
            int? taskId = null,
            int? featureId = null,
            int? techModuleId = null,
            int? priorityId = null,
            int? statusId = null,
            bool isActive = true)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Get, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", featureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", techModuleId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", priorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            List<TaskDetailsDTO> tasks = [];

            while (await reader.ReadAsync())
            {
                tasks.Add(MapTask(reader));
            }

            return tasks;
        }

        public async Task<TaskDetailsDTO?> GetTaskByIdAsync(int taskId)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapTask(reader);
            }

            return null;
        }

        #endregion

        #region Commands

        public async Task<bool> CreateAsync(TaskCreateDTO task)
        {
            //task.TaskId = int.Newint();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, task);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateAsync(TaskUpdateDTO task)
        {
            try
            {
                await using SqlConnection connection = await CreateConnectionAsync();
                await using SqlCommand command = new(StoredProcedureNames.Task.Update, connection);
                command.CommandType = CommandType.StoredProcedure;
                AddUpdateParameters(command, task);
                return await command.ExecuteNonQueryAsync() > 0;
            }

            catch (Exception ex)
            {
                return false;
            }
           
        }

        public async Task<bool> DeleteAsync(int taskId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", taskId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", updatedBy, SqlDbType.NVarChar));

            return await command.ExecuteNonQueryAsync() > 0;
        }


        public async Task<bool> UpdateDetailsAsync(TaskUpdateDetailsDTO task)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Task.UpdateDetails, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateDetailsParameters(command, task);
            return await command.ExecuteNonQueryAsync() > 0;
        }
        #endregion

        #region Parameter Configuration
        private static void AddCreateParameters(SqlCommand command, TaskCreateDTO task)
        {
            //command.Parameters.Add(DbParameterExtensions.Create("@TaskId", task.TaskId, SqlDbType.UniqueIdentifier));
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", task.FeatureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", task.TechModuleId, SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@BugId", task.BugId, SqlDbType.UniqueIdentifier));
            command.Parameters.Add(DbParameterExtensions.Create("@Title", task.Title, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", task.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", task.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", task.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedStartDate", task.EstimatedStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEndDate", task.EstimatedEndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate", task.ActualStartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate", task.ActualEndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@LatestUpdate", task.LatestUpdate, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes", task.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CreatedBy", task.CreatedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@AssignTo", task.AssignTo, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", task.AppId, SqlDbType.Int));
        }
        private static void AddUpdateParameters(SqlCommand command, TaskUpdateDTO task)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@TaskId", task.TaskId, SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", task.FeatureId, SqlDbType.UniqueIdentifier));
            //command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", task.TechModuleId, SqlDbType.UniqueIdentifier));
            //command.Parameters.Add(DbParameterExtensions.Create("@Title", task.Title, SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@Description", task.Description, SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", task.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", task.StatusId, SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@EstimatedStartDate", task.EstimatedStartDate, SqlDbType.Date));
            //command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEndDate", task.EstimatedEndDate, SqlDbType.Date));
            //command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate", task.ActualStartDate, SqlDbType.Date));
            //command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate", task.ActualEndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@LatestUpdate", task.LatestUpdate, SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@Notes", task.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", task.UpdatedBy, SqlDbType.NVarChar));
        }

        private static void AddUpdateDetailsParameters(SqlCommand command, TaskUpdateDetailsDTO task)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@TaskId",int.Parse(task.TaskId),SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId",string.IsNullOrEmpty(task.FeatureId) ? null : int.Parse(task.FeatureId),SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", string.IsNullOrEmpty(task.TechModuleId) ? null : int.Parse(task.TechModuleId),SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Title",task.Title,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description",task.Description,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId",task.PriorityId,SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId",task.StatusId,SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedStartDate",string.IsNullOrWhiteSpace(task.EstimatedStartDate) ? null : DateTime.Parse(task.EstimatedStartDate), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEndDate", string.IsNullOrWhiteSpace(task.EstimatedEndDate) ? null : DateTime.Parse(task.EstimatedEndDate),SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStartDate",string.IsNullOrWhiteSpace(task.ActualStartDate) ? null : DateTime.Parse(task.ActualStartDate),SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEndDate",string.IsNullOrWhiteSpace(task.ActualEndDate) ? null : DateTime.Parse(task.ActualEndDate),SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@LatestUpdate",task.LatestUpdate,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes",task.Notes,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy",task.UpdatedBy,SqlDbType.NVarChar));
        }
        #endregion

        #region Mapping
        private static TaskDetailsDTO MapTask(SqlDataReader reader)
        {
            //int descriptionOrdinal = reader.GetOrdinal("Description");
            //int estimatedStartDateOrdinal = reader.GetOrdinal("EstimatedStartDate");
            //int estimatedEndDateOrdinal = reader.GetOrdinal("EstimatedEndDate");
            //int actualStartDateOrdinal = reader.GetOrdinal("ActualStartDate");
            //int actualEndDateOrdinal = reader.GetOrdinal("ActualEndDate");
            //int latestUpdateOrdinal = reader.GetOrdinal("LatestUpdate");
            //int notesOrdinal = reader.GetOrdinal("Notes");
            //int updatedByOrdinal = reader.GetOrdinal("UpdatedBy");
            //int updatedDateTimeOrdinal = reader.GetOrdinal("UpdatedDateTime");

            return new TaskDetailsDTO
            {
                TaskId = reader.GetString(reader.GetOrdinal("TaskId")),

                FeatureId = reader.GetString(reader.GetOrdinal("FeatureId")),
                FeatureTitle = reader.GetString(reader.GetOrdinal("FeatureTitle")),

                TechModuleId = reader.GetString(reader.GetOrdinal("TechModuleId")),
                TechModule = reader.GetString(reader.GetOrdinal("TechModule")),

                BugId = reader.GetString(reader.GetOrdinal("BugId")),
                BugTitle = reader.GetString(reader.GetOrdinal("BugTitle")),

                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.GetString(reader.GetOrdinal("Description")),

                PriorityId = reader.GetInt32(reader.GetOrdinal("PriorityId")),
                Priority = reader.GetString(reader.GetOrdinal("Priority")),

                StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),

                EstimatedStartDate = reader.GetString(reader.GetOrdinal("EstimatedStartDate")),
                EstimatedEndDate = reader.GetString(reader.GetOrdinal("EstimatedEndDate")),

                ActualStartDate = reader.GetString(reader.GetOrdinal("ActualStartDate")),
                ActualEndDate = reader.GetString(reader.GetOrdinal("ActualEndDate")),

                LatestUpdate = reader.GetString(reader.GetOrdinal("LatestUpdate")),
                Notes = reader.GetString(reader.GetOrdinal("Notes")),

                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                CreatedDateTime = reader.GetString(reader.GetOrdinal("CreatedDateTime")),

                UpdatedBy = reader.GetString(reader.GetOrdinal("UpdatedBy")),
                UpdatedDateTime = reader.GetString(reader.GetOrdinal("UpdatedDateTime")),
                IsActive = reader.GetString(reader.GetOrdinal("IsActive")),
                AssignTo = reader.GetString(reader.GetOrdinal("AssignTo")),
                AppId = reader.GetString(reader.GetOrdinal("AppId")),
                Application = reader.GetString(reader.GetOrdinal("Application")),
            };
        }
        #endregion
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   
    }
}
