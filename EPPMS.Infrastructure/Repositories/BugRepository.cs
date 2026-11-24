using EPPMS.Application.DTOs.Bug;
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
    public class BugRepository : BaseRepository, IBugRepository
    {
        public BugRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<BugDetailsDTO>> GetBugsAsync(int? bugId = null, int? appId = null, int? severityId = null, int? priorityId = null, int? statusId = null, bool isActive = true)
        {
            List<BugDetailsDTO> bugs = [];
            try
            {
                await using SqlConnection connection = await CreateConnectionAsync();
                await using SqlCommand command = new(StoredProcedureNames.Bug.Get, connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));
                command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));
                command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", severityId, SqlDbType.Int));
                command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", priorityId, SqlDbType.Int));
                command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
                command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));

                await using SqlDataReader reader = await command.ExecuteReaderAsync();

              

                while (await reader.ReadAsync())
                {
                    bugs.Add(MapBug(reader));
                }

                return bugs;
            }
            catch (Exception ex)
            {
                return bugs;
            }
        }

        public async Task<BugDetailsDTO?> GetBugByIdAsync(int bugId)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapBug(reader);
            }

            return null;
        }

        #endregion

        #region Commands

        public async Task<bool> CreateAsync(BugCreateDTO bug)
        {        
            //bug.BugId = int.Newint();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, bug);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateAsync(BugUpdateDTO bug)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, bug);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int bugId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", updatedBy, SqlDbType.NVarChar));

            return await command.ExecuteNonQueryAsync() > 0;
        }
        #endregion
        #region Parameter Configuration

        private static void AddCreateParameters(SqlCommand command, BugCreateDTO bug)
        {
            //command.Parameters.Add(DbParameterExtensions.Create("@BugId", bug.BugId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", bug.AppId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@BugTitle", bug.BugTitle, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", bug.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@NumberOfUsersImpacted", bug.NumberOfUsersImpacted, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ReportedBy", bug.ReportedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ReportedDate", bug.ReportedDate, SqlDbType.DateTime2));
            command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", bug.SeverityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", bug.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UserBusinessImpact", bug.UserBusinessImpact, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ReproductionSteps", bug.ReproductionSteps, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RootCause", bug.RootCause, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@AssignedTo", bug.AssignedTo, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", bug.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@WorkaroundAvailable", bug.WorkaroundAvailable, SqlDbType.Bit));
            command.Parameters.Add(DbParameterExtensions.Create("@StartDate", bug.StartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EndDate", bug.EndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseDate", bug.ReleaseDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseStatusId", bug.ReleaseStatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEffort", bug.EstimatedEffort, SqlDbType.Decimal));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEffort", bug.ActualEffort, SqlDbType.Decimal));
            //command.Parameters.Add(DbParameterExtensions.Create("@TestingStatusId", bug.TestingStatusId, SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@ProductionDeploymentDate", bug.ProductionDeploymentDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@CommentsUpdates", bug.CommentsUpdates, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CreatedBy", bug.CreatedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@BugTypeId", bug.BugTypeId, SqlDbType.Int));
        }

        private static void AddUpdateParameters(SqlCommand command, BugUpdateDTO bug)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@BugId", int.Parse(bug.BugId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", int.Parse(bug.AppId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@BugTitle", bug.BugTitle, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", string.IsNullOrWhiteSpace(bug.Description) ? DBNull.Value : bug.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@NumberOfUsersImpacted", string.IsNullOrWhiteSpace(bug.NumberOfUsersImpacted) ? DBNull.Value : Convert.ToInt32(bug.NumberOfUsersImpacted), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ReportedBy", bug.ReportedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ReportedDate",string.IsNullOrWhiteSpace(bug.ReportedDate) ? DBNull.Value : DateTime.Parse(bug.ReportedDate), SqlDbType.DateTime2));
            command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", Convert.ToInt32(bug.SeverityId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", Convert.ToInt32(bug.PriorityId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UserBusinessImpact", string.IsNullOrWhiteSpace(bug.UserBusinessImpact) ? DBNull.Value : bug.UserBusinessImpact, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ReproductionSteps", string.IsNullOrWhiteSpace(bug.ReproductionSteps) ? DBNull.Value : bug.ReproductionSteps, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RootCause", string.IsNullOrWhiteSpace(bug.RootCause) ? DBNull.Value : bug.RootCause, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@AssignedTo", string.IsNullOrWhiteSpace(bug.AssignedTo) ? DBNull.Value : bug.AssignedTo, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId",  Convert.ToInt32(bug.StatusId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@WorkaroundAvailable", bug.WorkaroundAvailable == "1", SqlDbType.Bit));
            command.Parameters.Add(DbParameterExtensions.Create("@StartDate", string.IsNullOrWhiteSpace(bug.StartDate) ? DBNull.Value : DateTime.Parse(bug.StartDate), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EndDate", string.IsNullOrWhiteSpace(bug.EndDate) ? DBNull.Value : DateTime.Parse(bug.EndDate), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseDate", string.IsNullOrWhiteSpace(bug.ReleaseDate) ? DBNull.Value : DateTime.Parse(bug.ReleaseDate), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseStatusId", Convert.ToInt32(bug.ReleaseStatusId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@EstimatedEffort", string.IsNullOrWhiteSpace(bug.EstimatedEffort) ? DBNull.Value : Convert.ToDecimal(bug.EstimatedEffort), SqlDbType.Decimal));
            command.Parameters.Add(DbParameterExtensions.Create("@ActualEffort", string.IsNullOrWhiteSpace(bug.ActualEffort) ? DBNull.Value : Convert.ToDecimal(bug.ActualEffort), SqlDbType.Decimal));
            //command.Parameters.Add(DbParameterExtensions.Create("@TestingStatusId", Convert.ToInt32(bug.TestingStatusId), SqlDbType.Int));
            //command.Parameters.Add(DbParameterExtensions.Create("@ProductionDeploymentDate", string.IsNullOrWhiteSpace(bug.ProductionDeploymentDate) ? DBNull.Value : DateTime.Parse(bug.ProductionDeploymentDate), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@CommentsUpdates", string.IsNullOrWhiteSpace(bug.CommentsUpdates) ? DBNull.Value : bug.CommentsUpdates, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", bug.UpdatedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@BugTypeId", string.IsNullOrWhiteSpace(bug.BugTypeId) ? DBNull.Value : Convert.ToInt32(bug.BugTypeId), SqlDbType.Int));
        }
        #endregion
        #region Mapping

        private static BugDetailsDTO MapBug(SqlDataReader reader)
        {
            return new BugDetailsDTO
            {
                BugId = reader["BugId"]?.ToString() ?? string.Empty,
                AppId = reader["AppId"]?.ToString() ?? string.Empty,
                ApplicationModule = reader["ApplicationModule"]?.ToString() ?? string.Empty,
                BugTitle = reader["BugTitle"]?.ToString() ?? string.Empty,
                Description = reader["Description"]?.ToString() ?? string.Empty,
                NumberOfUsersImpacted = reader["NumberOfUsersImpacted"]?.ToString() ?? string.Empty,
                ReportedBy = reader["ReportedBy"]?.ToString() ?? string.Empty,
                ReportedDate = reader["ReportedDate"]?.ToString() ?? string.Empty,
                SeverityId = reader["SeverityId"]?.ToString() ?? string.Empty,
                Severity = reader["Severity"]?.ToString() ?? string.Empty,
                PriorityId = reader["PriorityId"]?.ToString() ?? string.Empty,
                Priority = reader["Priority"]?.ToString() ?? string.Empty,
                UserBusinessImpact = reader["UserBusinessImpact"]?.ToString() ?? string.Empty,
                ReproductionSteps = reader["ReproductionSteps"]?.ToString() ?? string.Empty,
                RootCause = reader["RootCause"]?.ToString() ?? string.Empty,
                AssignedTo = reader["AssignedTo"]?.ToString() ?? string.Empty,
                StatusId = reader["StatusId"]?.ToString() ?? string.Empty,
                Status = reader["Status"]?.ToString() ?? string.Empty,
                WorkaroundAvailable = reader["WorkaroundAvailable"]?.ToString() ?? string.Empty,
                StartDate = reader["StartDate"]?.ToString() ?? string.Empty,
                EndDate = reader["EndDate"]?.ToString() ?? string.Empty,
                ReleaseDate = reader["ReleaseDate"]?.ToString() ?? string.Empty,
                ReleaseStatusId = reader["ReleaseStatusId"]?.ToString() ?? string.Empty,
                ReleaseStatus = reader["ReleaseStatus"]?.ToString() ?? string.Empty,
                EstimatedEffort = reader["EstimatedEffort"]?.ToString() ?? string.Empty,
                ActualEffort = reader["ActualEffort"]?.ToString() ?? string.Empty,
                TestingStatusId = reader["TestingStatusId"]?.ToString() ?? string.Empty,
                TestingStatus = reader["TestingStatus"]?.ToString() ?? string.Empty,
                //ProductionDeploymentDate = reader["ProductionDeploymentDate"]?.ToString() ?? string.Empty,
                CommentsUpdates = reader["CommentsUpdates"]?.ToString() ?? string.Empty,
                CreatedBy = reader["CreatedBy"]?.ToString() ?? string.Empty,
                CreatedDateTime = reader["CreatedDateTime"]?.ToString() ?? string.Empty,
                UpdatedBy = reader["UpdatedBy"]?.ToString() ?? string.Empty,
                UpdatedDateTime = reader["UpdatedDateTime"]?.ToString() ?? string.Empty,
                IsActive = reader["IsActive"]?.ToString() ?? string.Empty,
                BugTypeId = reader["BugTypeId"]?.ToString() ?? string.Empty,
                BugType = reader["BugType"]?.ToString() ?? string.Empty
            };
        }

        #endregion
    }
}
 