using EPPMS.Application.DTOs.TechnicalModule;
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
    public sealed class TechnicalModuleRepository : BaseRepository, ITechnicalModuleRepository
    {
        public TechnicalModuleRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<TechnicalModuleDetailsDTO>> GetTechnicalModulesAsync(
            int? techModuleId = null,
            int? technologyAreaId = null,
            int? priorityId = null,
            int? statusId = null,
            bool isActive = true)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Get, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", techModuleId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechnologyAreaId", technologyAreaId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", priorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            List<TechnicalModuleDetailsDTO> technicalModules = [];

            while (await reader.ReadAsync())
            {
                technicalModules.Add(MapTechnicalModule(reader));
            }

            return technicalModules;
        }

        public async Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleByIdAsync(int techModuleId)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", techModuleId, SqlDbType.Int));

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapTechnicalModule(reader);
            }

            return null;
        }
        #endregion

        #region Commands

        public async Task<bool> CreateAsync(TechnicalModuleCreateDTO technicalModule)
        {
            //technicalModule.TechModuleId = int.Newint();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, technicalModule);
            return await command.ExecuteNonQueryAsync() > 0;
        }
                             
        public async Task<bool> UpdateAsync(TechnicalModuleUpdateDTO technicalModule)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, technicalModule);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int techModuleId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", techModuleId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", updatedBy, SqlDbType.NVarChar));
            return await command.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Parameter Configuration

        private static void AddCreateParameters(SqlCommand command, TechnicalModuleCreateDTO technicalModule)
        {
            //command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", technicalModule.TechModuleId, SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@ApplicationId", technicalModule.ApplicationId, SqlDbType.UniqueIdentifier));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModule", technicalModule.TechModule, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@TechnologyAreaId", technicalModule.TechnologyAreaId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatus", technicalModule.ApprovalStatusId, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", technicalModule.Description, SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@Reason", technicalModule.Reason, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", technicalModule.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", technicalModule.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PlannedStart", technicalModule.PlannedStart, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@TargetCompletion", technicalModule.TargetCompletion, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStart", technicalModule.ActualStart, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualCompletion", technicalModule.ActualCompletion, SqlDbType.Date));
            //command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEffort", technicalModule.EstimatedEffort, SqlDbType.Decimal));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEffort", technicalModule.ActualEffort, SqlDbType.Decimal));
            command.Parameters.Add(DbParameterExtensions.Create("@ApproveBy", String.IsNullOrEmpty(technicalModule.ApproveBy) ? "" : technicalModule.ApproveBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@LatestUpdate", technicalModule.LatestUpdate, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes", technicalModule.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CreatedBy", technicalModule.CreatedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApplicationId", technicalModule.ApplicationId, SqlDbType.Int));
        }

        private static void AddUpdateParameters(SqlCommand command, TechnicalModuleUpdateDTO technicalModule)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@TechModuleId", int.Parse(technicalModule.TechModuleId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TechModule",technicalModule.TechModule,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@TechnologyAreaId",Convert.ToInt32(technicalModule.TechnologyAreaId), SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@TaskTitle",technicalModule.TaskTitle,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description",string.IsNullOrWhiteSpace(technicalModule.Description) ? DBNull.Value : technicalModule.Description, SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@Reason", string.IsNullOrWhiteSpace(technicalModule.Reason) ? DBNull.Value : technicalModule.Reason,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId",Convert.ToInt32(technicalModule.PriorityId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId",Convert.ToInt32(technicalModule.StatusId),SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PlannedStart",string.IsNullOrWhiteSpace(technicalModule.PlannedStart) ? DBNull.Value : DateTime.Parse(technicalModule.PlannedStart), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@TargetCompletion", string.IsNullOrWhiteSpace(technicalModule.TargetCompletion) ? DBNull.Value : DateTime.Parse(technicalModule.TargetCompletion), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualStart",string.IsNullOrWhiteSpace(technicalModule.ActualStart) ? DBNull.Value : DateTime.Parse(technicalModule.ActualStart),SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualCompletion",string.IsNullOrWhiteSpace(technicalModule.ActualCompletion) ? DBNull.Value : DateTime.Parse(technicalModule.ActualCompletion), SqlDbType.Date));
            //command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEffort",string.IsNullOrWhiteSpace(technicalModule.EstimatedEffort) ? DBNull.Value : Convert.ToDecimal(technicalModule.EstimatedEffort), SqlDbType.Decimal));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEffort",string.IsNullOrWhiteSpace(technicalModule.ActualEffort) ? DBNull.Value : Convert.ToDecimal(technicalModule.ActualEffort), SqlDbType.Decimal));
            //command.Parameters.Add(DbParameterExtensions.Create("@ReleaseImpact", technicalModule.ReleaseImpact, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@LatestUpdate",string.IsNullOrWhiteSpace(technicalModule.LatestUpdate) ? DBNull.Value : technicalModule.LatestUpdate,  SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes",string.IsNullOrWhiteSpace(technicalModule.Notes) ? DBNull.Value : technicalModule.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", technicalModule.UpdatedBy,SqlDbType.NVarChar));
            //command.Parameters.Add(DbParameterExtensions.Create("@IsActive", technicalModule.IsActive,SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatusId", Convert.ToInt32(technicalModule.ApprovalStatus), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApproveBy", string.IsNullOrWhiteSpace(technicalModule.ApproveBy) ? DBNull.Value : technicalModule.ApproveBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApplicationId", technicalModule.ApplicationId, SqlDbType.Int));
        }
        #endregion

        #region Mapping

        private static TechnicalModuleDetailsDTO MapTechnicalModule(SqlDataReader reader)
        {
            try
            {
                return new TechnicalModuleDetailsDTO
                {
                    TechModuleId = reader["TechModuleId"]?.ToString() ?? string.Empty,
                    TechModule = reader["TechModule"]?.ToString() ?? string.Empty,
                    TechnologyAreaId = reader["TechnologyAreaId"]?.ToString() ?? string.Empty,
                    TechnologyArea = reader["TechnologyArea"]?.ToString() ?? string.Empty,
                    ApprovalStatus = reader["ApprovalStatus"]?.ToString() ?? string.Empty,
                    Description = reader["Description"]?.ToString() ?? string.Empty,
                    //Reason = reader["Reason"]?.ToString() ?? string.Empty,
                    PriorityId = reader["PriorityId"]?.ToString() ?? string.Empty,
                    Priority = reader["Priority"]?.ToString() ?? string.Empty,
                    StatusId = reader["StatusId"]?.ToString() ?? string.Empty,
                    Status = reader["Status"]?.ToString() ?? string.Empty,
                    ApproveBy = reader["ApproveBy"]?.ToString() ?? string.Empty,
                    PlannedStart = reader["PlannedStart"]?.ToString() ?? string.Empty,
                    TargetCompletion = reader["TargetCompletion"]?.ToString() ?? string.Empty,
                    ActualStart = reader["ActualStart"]?.ToString() ?? string.Empty,
                    ActualCompletion = reader["ActualCompletion"]?.ToString() ?? string.Empty,
                    //EstimatedEffort = reader["EstimatedEffort"]?.ToString() ?? string.Empty,
                    ActualEffort = reader["ActualEffort"]?.ToString() ?? string.Empty,
                    ApprovalStatusId = reader["ApprovalStatusId"]?.ToString() ?? string.Empty,
                    LatestUpdate = reader["LatestUpdate"]?.ToString() ?? string.Empty,
                    Notes = reader["Notes"]?.ToString() ?? string.Empty,
                    CreatedBy = reader["CreatedBy"]?.ToString() ?? string.Empty,
                    CreatedDateTime = reader["CreatedDateTime"]?.ToString() ?? string.Empty,
                    UpdatedBy = reader["UpdatedBy"]?.ToString() ?? string.Empty,
                    UpdatedDateTime = reader["UpdatedDateTime"]?.ToString() ?? string.Empty,
                    IsActive = reader["IsActive"]?.ToString() ?? string.Empty,
                    ApplicationId = reader["ApplicationId"]?.ToString() ?? string.Empty,
                    Application = reader["Application"]?.ToString() ?? string.Empty
                };
            }
            catch(Exception ex)
            {
                return new TechnicalModuleDetailsDTO();
            }
        }

        #endregion
    }
}
  
