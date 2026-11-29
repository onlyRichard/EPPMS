
using System.Data;
using System.Globalization;
using EPPMS.Application.DTOs.TechnicalModule;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace EPPMS.Infrastructure.Repositories
{
    public sealed class TechnicalModuleRepository : BaseRepository, ITechnicalModuleRepository
    {
        public TechnicalModuleRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries
        public async Task<List<TechnicalModuleListResponseDTO>> GetTechnicalModulesAsync(int? techModuleId = null, int? technologyAreaId = null, int? priorityId = null, int? statusId = null, bool isActive = true, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Get, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddIntParameter(command, "@TechModuleId", techModuleId);
            AddIntParameter(command, "@TechnologyAreaId", technologyAreaId);
            AddIntParameter(command, "@PriorityId", priorityId);
            AddIntParameter(command, "@StatusId", statusId);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            List<TechnicalModuleListResponseDTO> technicalModules = [];
            while (await reader.ReadAsync(cancellationToken))
            {
                technicalModules.Add(MapTechnicalModuleList(reader));
            }
            return technicalModules;
        }

        public async Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleByIdAsync(int techModuleId, CancellationToken cancellationToken = default)
        {
            ValidatePositiveId(techModuleId, nameof(techModuleId));
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddIntParameter(command, "@TechModuleId", techModuleId);
            await using SqlDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? MapTechnicalModuleDetails(reader) : null;
        }
        #endregion

        #region Commands
        public async Task<bool> CreateAsync(TechnicalModuleCreateDTO technicalModule, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(technicalModule);
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, technicalModule);
            return await ExecuteSuccessAsync(command, cancellationToken);
        }

        public async Task<bool> UpdateAsync(TechnicalModuleUpdateDTO technicalModule, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(technicalModule);
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, technicalModule);
            try
            {
                return await ExecuteSuccessAsync(command, cancellationToken);
            }
            catch (SqlException ex) when (ex.Number == 50014)
            {
                throw new NotFoundException($"Technical Module '{technicalModule.TechModuleId}' was not found.");
            }
        }

        public async Task<bool> DeleteAsync(int techModuleId, string updatedBy, CancellationToken cancellationToken = default)
        {
            ValidatePositiveId(techModuleId, nameof(techModuleId));
            cancellationToken.ThrowIfCancellationRequested();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.TechnicalModule.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddIntParameter(command, "@TechModuleId", techModuleId);
            AddStringParameter(command, "@UpdatedBy", updatedBy, 32);
            try
            {
                return await ExecuteSuccessAsync(command, cancellationToken);
            }
            catch (SqlException ex) when (ex.Number == 50014)
            {
                throw new NotFoundException($"Technical Module '{techModuleId}' was not found.");
            }
        }
        #endregion

        #region Parameter Configuration
        private static void AddCreateParameters(SqlCommand command, TechnicalModuleCreateDTO technicalModule)
        {
            AddStringParameter(command, "@TechModule", technicalModule.TechModule, 200);
            AddIntParameter(command, "@AppId", technicalModule.ApplicationId);
            AddIntParameter(command, "@TechnologyAreaId", technicalModule.TechnologyAreaId);
            AddStringParameter(command, "@Description", technicalModule.Description, -1);
            AddIntParameter(command, "@PriorityId", technicalModule.PriorityId);
            AddIntParameter(command, "@StatusId", technicalModule.StatusId);
            AddStringParameter(command, "@ApproveBy", technicalModule.ApproveBy, -1);
            AddDateParameter(command, "@TargetStartDate", technicalModule.TargetStartDate);
            AddDateParameter(command, "@ActualStart", technicalModule.ActualStart);
            AddDateParameter(command, "@TargetCompletion", technicalModule.TargetCompletion);
            AddDateParameter(command, "@ActualCompletion", technicalModule.ActualCompletion);
            AddStringParameter(command, "@Notes", technicalModule.Notes, -1);
            AddStringParameter(command, "@CreatedBy", technicalModule.CreatedBy, 32);
        }

        private static void AddUpdateParameters(SqlCommand command, TechnicalModuleUpdateDTO technicalModule)
        {
            AddIntParameter(command, "@TechModuleId", ParseRequiredId(technicalModule.TechModuleId, nameof(technicalModule.TechModuleId)));
            AddStringParameter(command, "@TechModule", technicalModule.TechModule, 200);
            AddIntParameter(command, "@AppId", ParseRequiredId(technicalModule.ApplicationId, nameof(technicalModule.ApplicationId)));
            AddIntParameter(command, "@TechnologyAreaId", ParseOptionalId(technicalModule.TechnologyAreaId, nameof(technicalModule.TechnologyAreaId)));
            AddStringParameter(command, "@Description", technicalModule.Description, -1);
            AddIntParameter(command, "@PriorityId", ParseRequiredId(technicalModule.PriorityId, nameof(technicalModule.PriorityId)));
            AddIntParameter(command, "@StatusId", ParseRequiredId(technicalModule.StatusId, nameof(technicalModule.StatusId)));
            AddStringParameter(command, "@ApproveBy", technicalModule.ApproveBy, -1);
            AddDateParameter(command, "@TargetStartDate", technicalModule.TargetStartDate);
            AddDateParameter(command, "@ActualStart", technicalModule.ActualStart);
            AddDateParameter(command, "@TargetCompletion", technicalModule.TargetCompletion);
            AddDateParameter(command, "@ActualCompletion", technicalModule.ActualCompletion);
            AddStringParameter(command, "@Notes", technicalModule.Notes, -1);
            AddStringParameter(command, "@UpdatedBy", technicalModule.UpdatedBy, 32);
        }
        #endregion

        #region Mapping
        private static TechnicalModuleListResponseDTO MapTechnicalModuleList(SqlDataReader reader)
        {
            return new TechnicalModuleListResponseDTO
            {
                TechModuleId = ReadString(reader, "TechModuleId"),
                TechModule = ReadString(reader, "TechModule"),
                Application = ReadString(reader, "Application"),
                Description = ReadString(reader, "Description"),
                Priority = ReadString(reader, "Priority"),
                Status = ReadString(reader, "Status")
            };
        }

        private static TechnicalModuleDetailsDTO MapTechnicalModuleDetails(SqlDataReader reader)
        {
            return new TechnicalModuleDetailsDTO
            {
                TechModuleId = ReadString(reader, "TechModuleId"),
                TechModule = ReadString(reader, "TechModule"),
                ApplicationId = ReadString(reader, "ApplicationId"),
                TechnologyAreaId = ReadString(reader, "TechnologyAreaId"),
                Description = ReadString(reader, "Description"),
                PriorityId = ReadString(reader, "PriorityId"),
                CreatedBy = ReadString(reader, "CreatedBy"),
                ApproveBy = ReadString(reader, "ApproveBy"),
                StatusId = ReadString(reader, "StatusId"),
                TargetStartDate = ReadString(reader, "TargetStartDate"),
                ActualStart = ReadString(reader, "ActualStart"),
                TargetCompletion = ReadString(reader, "TargetCompletion"),
                ActualCompletion = ReadString(reader, "ActualCompletion"),
                Notes = ReadString(reader, "Notes"),
                UpdatedDateTime = ReadString(reader, "UpdatedDateTime")
            };
        }
        #endregion

        #region Helpers
        private static void AddIntParameter(SqlCommand command, string name, int? value)
        {
            command.Parameters.Add(name, SqlDbType.Int).Value = value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static void AddStringParameter(SqlCommand command, string name, string? value, int size)
        {
            if (size > 0 && value is not null && value.Length > size)
            {
                throw new ArgumentException($"{name} must not exceed {size} characters.", name);
            }
            command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)value.Trim();
        }

        private static void AddDateParameter(SqlCommand command, string name, DateTime? value)
        {
            command.Parameters.Add(name, SqlDbType.Date).Value = value.HasValue ? (object)value.Value.Date : DBNull.Value;
        }

        private static int ParseRequiredId(string? value, string fieldName)
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id <= 0)
            {
                throw new ArgumentException($"{fieldName} must be a valid positive integer.", fieldName);
            }
            return id;
        }

        private static int? ParseOptionalId(string? value, string fieldName)
        {
            return string.IsNullOrWhiteSpace(value) ? null : ParseRequiredId(value, fieldName);
        }

        private static void ValidatePositiveId(int value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(fieldName, "ID must be a positive integer.");
            }
        }

        private static string ReadString(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static async Task<bool> ExecuteSuccessAsync(SqlCommand command, CancellationToken cancellationToken)
        {
            object? result = await command.ExecuteScalarAsync(cancellationToken);
            return result is bool success && success;
        }
        #endregion
    }
}
