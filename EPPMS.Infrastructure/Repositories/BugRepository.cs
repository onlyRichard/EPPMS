
using EPPMS.Application.DTOs.Bug;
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
    public class BugRepository : BaseRepository, IBugRepository
    {
        public BugRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<BugListItemDTO>> GetBugsAsync(int? bugId = null, int? appId = null, int? severityId = null, int? statusId = null, bool isActive = true, int? bugTypeId = null, CancellationToken cancellationToken = default)
        {
            List<BugListItemDTO> bugs = [];
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Get, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", severityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));
            command.Parameters.Add(DbParameterExtensions.Create("@BugTypeId", bugTypeId, SqlDbType.Int));
            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                bugs.Add(MapBugListItem(reader));
            }
            return bugs;
        }

        public async Task<BugDetailsDTO?> GetBugByIdAsync(int bugId, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));
            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? MapBugDetails(reader) : null;
        }

        #endregion

        #region Commands

        public async Task<bool> CreateAsync(BugCreateDTO bug, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, bug);
            object? result = await command.ExecuteScalarAsync(cancellationToken);
            return result is bool success && success;
        }

        public async Task<bool> UpdateAsync(BugUpdateDTO bug, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, bug);
            object? result = await command.ExecuteScalarAsync(cancellationToken);
            return result is bool success && success;
        }

        public async Task<bool> DeleteAsync(int bugId, string updatedBy, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Bug.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bugId, SqlDbType.Int));
            AddStringParameter(command, "@UpdatedBy", updatedBy, 32);
            object? result = await command.ExecuteScalarAsync(cancellationToken);
            return result is bool success && success;
        }

        #endregion

        #region Parameter Configuration

        private static void AddCreateParameters(SqlCommand command, BugCreateDTO bug)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", bug.AppId, SqlDbType.Int));
            AddStringParameter(command, "@BugTitle", bug.BugTitle, 250);
            AddStringParameter(command, "@Description", bug.Description, -1);
            AddStringParameter(command, "@NumberOfUsersImpacted", bug.NumberOfUsersImpacted, 100);
            AddStringParameter(command, "@ReportedBy", bug.ReportedBy, 200);
            AddDateTimeParameter(command, "@ReportedDate", bug.ReportedDate);
            command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", bug.SeverityId, SqlDbType.Int));
            AddStringParameter(command, "@ReproductionSteps", bug.ReproductionSteps, -1);
            AddStringParameter(command, "@AssignedTo", bug.AssignedTo, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", bug.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StartDate", bug.StartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EndDate", bug.EndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseDate", bug.ReleaseDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseStatusId", bug.ReleaseStatusId, SqlDbType.Int));
            AddDecimalParameter(command, "@EstimatedEffort", bug.EstimatedEffort);
            AddDecimalParameter(command, "@ActualEffort", bug.ActualEffort);
            command.Parameters.Add(DbParameterExtensions.Create("@TestingStatusId", bug.TestingStatusId, SqlDbType.Int));
            AddStringParameter(command, "@CommentsUpdates", bug.CommentsUpdates, -1);
            command.Parameters.Add(DbParameterExtensions.Create("@BugTypeId", bug.BugTypeId, SqlDbType.Int));
            AddStringParameter(command, "@CreatedBy", bug.CreatedBy, 32);
        }

        private static void AddUpdateParameters(SqlCommand command, BugUpdateDTO bug)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@BugId", bug.BugId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", bug.AppId, SqlDbType.Int));
            AddStringParameter(command, "@BugTitle", bug.BugTitle, 250);
            AddStringParameter(command, "@Description", bug.Description, -1);
            AddStringParameter(command, "@NumberOfUsersImpacted", bug.NumberOfUsersImpacted, 100);
            AddStringParameter(command, "@ReportedBy", bug.ReportedBy, 200);
            AddDateTimeParameter(command, "@ReportedDate", bug.ReportedDate);
            command.Parameters.Add(DbParameterExtensions.Create("@SeverityId", bug.SeverityId, SqlDbType.Int));
            AddStringParameter(command, "@ReproductionSteps", bug.ReproductionSteps, -1);
            AddStringParameter(command, "@AssignedTo", bug.AssignedTo, 32);
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", bug.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StartDate", bug.StartDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@EndDate", bug.EndDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseDate", bug.ReleaseDate, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@ReleaseStatusId", bug.ReleaseStatusId, SqlDbType.Int));
            AddDecimalParameter(command, "@EstimatedEffort", bug.EstimatedEffort);
            AddDecimalParameter(command, "@ActualEffort", bug.ActualEffort);
            command.Parameters.Add(DbParameterExtensions.Create("@TestingStatusId", bug.TestingStatusId, SqlDbType.Int));
            AddStringParameter(command, "@CommentsUpdates", bug.CommentsUpdates, -1);
            command.Parameters.Add(DbParameterExtensions.Create("@BugTypeId", bug.BugTypeId, SqlDbType.Int));
            AddStringParameter(command, "@UpdatedBy", bug.UpdatedBy, 32);
        }

        private static void AddStringParameter(SqlCommand command, string name, string? value, int size)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.NVarChar, size);
            parameter.Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
        }

        private static void AddDateTimeParameter(SqlCommand command, string name, DateTime? value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.DateTime2);
            parameter.Scale = 7;
            parameter.Value = (object?)value ?? DBNull.Value;
        }

        private static void AddDecimalParameter(SqlCommand command, string name, decimal? value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = (object?)value ?? DBNull.Value;
        }

        #endregion

        #region Mapping

        private static BugListItemDTO MapBugListItem(SqlDataReader reader)
        {
            return new BugListItemDTO
            {
                BugId = ReadString(reader, "BugId"),
                AppId = ReadString(reader, "AppId"),
                ApplicationModule = ReadString(reader, "ApplicationModule"),
                BugTypeId = ReadString(reader, "BugTypeId"),
                BugType = ReadString(reader, "BugType"),
                BugTitle = ReadString(reader, "BugTitle"),
                Description = ReadString(reader, "Description"),
                StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                Status = ReadString(reader, "Status")
            };
        }

        private static BugDetailsDTO MapBugDetails(SqlDataReader reader)
        {
            return new BugDetailsDTO
            {
                BugId = ReadString(reader, "BugId"),
                AppId = ReadString(reader, "AppId"),
                ApplicationModule = ReadString(reader, "ApplicationModule"),
                BugTypeId = ReadString(reader, "BugTypeId"),
                BugType = ReadString(reader, "BugType"),
                BugTitle = ReadString(reader, "BugTitle"),
                Description = ReadString(reader, "Description"),
                StatusId = reader.GetInt32(reader.GetOrdinal("StatusId")),
                Status = ReadString(reader, "Status"),
                NumberOfUsersImpacted = ReadString(reader, "NumberOfUsersImpacted"),
                ReportedBy = ReadString(reader, "ReportedBy"),
                ReportedDate = ReadString(reader, "ReportedDate"),
                SeverityId = ReadString(reader, "SeverityId"),
                ReproductionSteps = ReadString(reader, "ReproductionSteps"),
                AssignedTo = ReadString(reader, "AssignedTo"),
                StartDate = ReadString(reader, "StartDate"),
                EndDate = ReadString(reader, "EndDate"),
                ReleaseDate = ReadString(reader, "ReleaseDate"),
                ReleaseStatusId = ReadString(reader, "ReleaseStatusId"),
                EstimatedEffort = ReadString(reader, "EstimatedEffort"),
                ActualEffort = ReadString(reader, "ActualEffort"),
                TestingStatusId = ReadString(reader, "TestingStatusId"),
                CommentsUpdates = ReadString(reader, "CommentsUpdates"),
                Severity = ReadString(reader, "Severity"),
                ReleaseStatus = ReadString(reader, "ReleaseStatus"),
                TestingStatus = ReadString(reader, "TestingStatus")
            };
        }

        private static string ReadString(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        #endregion
    }
}
