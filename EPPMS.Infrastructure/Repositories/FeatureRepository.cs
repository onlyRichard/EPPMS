using EPPMS.Application.DTOs.Feature;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace EPPMS.Infrastructure.Repositories
{
    public sealed class FeatureRepository : BaseRepository, IFeatureRepository
    {
        public FeatureRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries
        public async Task<List<FeatureListResponseDTO>> GetFeaturesAsync(string? search = null, int? appId = null, int? priorityId = null, int? statusId = null, int? requestTypeId = null, bool isActive = true)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Get, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@Search", search, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", priorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", statusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@RequestTypeId", requestTypeId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));
            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            List<FeatureListResponseDTO> features = [];
            while (await reader.ReadAsync())
            {
                features.Add(MapFeatureList(reader));
            }
            return features;
        }
        public async Task<FeatureDetailsDTO?> GetFeatureByIdAsync(int featureId)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", featureId, SqlDbType.Int));
            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapFeatureDetails(reader);
            }

            return null;
        }

        #endregion

        #region Commands
        public async Task<bool> CreateAsync(FeatureCreateDTO feature)
        {
            ArgumentNullException.ThrowIfNull(feature);
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, feature);
            object? result = await command.ExecuteScalarAsync();
            return result is bool success && success;
        }

        public async Task<bool> UpdateAsync(FeatureUpdateDTO feature)
        {
            ArgumentNullException.ThrowIfNull(feature);
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, feature);
            object? result = await command.ExecuteScalarAsync();
            return result is bool success && success;
        }

        public async Task<bool> DeleteAsync(int featureId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", featureId, SqlDbType.Int));
            AddStringParameter(command,"@UpdatedBy", updatedBy, 32);
            object? result = await command.ExecuteScalarAsync();
            return result is bool success && success;
        }

        #endregion

        #region Create Parameters
        private static void AddCreateParameters(SqlCommand command, FeatureCreateDTO feature)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@AppId",feature.AppId,SqlDbType.Int));
            AddStringParameter(command,"@Title",feature.Title,250);
            command.Parameters.Add(DbParameterExtensions.Create("@RequestTypeId",feature.RequestTypeId,SqlDbType.Int));
            AddStringParameter(command,"@Description",feature.Description,-1);
            AddStringParameter(command,"@RequestedBy",feature.RequestedBy,32);
            AddStringParameter(command,"@CommunicatedBy",feature.CommunicatedBy,200);
            AddDateParameter(command,"@DateRaised",feature.DateRaised);
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId",feature.PriorityId,SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatusId",feature.ApprovalStatusId,SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId",feature.StatusId, SqlDbType.Int));
            AddDateParameter(command,"@StartDate",feature.StartDate);
            AddDateParameter(command,"@EndDate",feature.EndDate);
            AddDateParameter(command,"@TargetRelease",feature.TargetRelease);
            AddStringParameter(command,"@LinksNotes",feature.LinksNotes,-1);
            AddStringParameter(command,"@CreatedBy",feature.CreatedBy,32);
        }

        #endregion

        #region Update Parameters
        private static void AddUpdateParameters(SqlCommand command, FeatureUpdateDTO feature)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId",ParseRequiredId(feature.FeatureId,nameof(feature.FeatureId)), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId",ParseRequiredId(feature.AppId,nameof(feature.AppId)),SqlDbType.Int));
            AddStringParameter(command,"@Title",feature.Title,250);
            command.Parameters.Add(DbParameterExtensions.Create("@RequestTypeId",ParseRequiredId(feature.RequestTypeId,nameof(feature.RequestTypeId)),SqlDbType.Int));
            AddStringParameter(command,"@Description",feature.Description,-1);
            AddStringParameter(command,"@RequestedBy",feature.RequestedBy,32);
            AddStringParameter(command, "@CommunicatedBy", feature.CommunicatedBy, 200);
            AddDateParameter(command, "@DateRaised",feature.DateRaised);
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", ParseRequiredId( feature.PriorityId, nameof(feature.PriorityId)),SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatusId",ParseRequiredId(feature.ApprovalStatusId, nameof(feature.ApprovalStatusId)), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", ParseRequiredId(feature.StatusId, nameof(feature.StatusId)), SqlDbType.Int));
            AddDateParameter(command, "@StartDate", feature.StartDate);
            AddDateParameter(command, "@EndDate", feature.EndDate);
            AddDateParameter(command, "@TargetRelease", feature.TargetRelease);
            AddStringParameter(command, "@LinksNotes", feature.LinksNotes, -1);
            AddStringParameter(command, "@UpdatedBy", feature.UpdatedBy, 32);
        }
        #endregion

        #region Parameter Helpers
        private static void AddStringParameter(SqlCommand command, string parameterName, string? value, int size)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.NVarChar, size);
            parameter.Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
        }

        private static void AddDateParameter(SqlCommand command, string parameterName, DateTime? value)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.Date);
            parameter.Value = value.HasValue ? value.Value.Date : DBNull.Value;
        }

        private static int ParseRequiredId(string? value, string parameterName)
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id <= 0)
            {
                throw new ArgumentException($"Invalid {parameterName}.", parameterName);
            }
            return id;
        }
        #endregion

        #region Mapping
        private static FeatureListResponseDTO MapFeatureList(SqlDataReader reader)
        {
            return new FeatureListResponseDTO
            {
                FeatureId = ReadString(reader, "FeatureId"),
                ApplicationModule = ReadString(reader, "ApplicationModule"),
                RequestType = ReadString(reader, "RequestType"),
                Description = ReadString(reader, "Description"),
                Priority = ReadString(reader, "Priority"),
                Status = ReadString(reader, "Status")
            };
        }

        private static FeatureDetailsDTO MapFeatureDetails(SqlDataReader reader)
        {
            return new FeatureDetailsDTO
            {
                FeatureId = ReadString(reader, "FeatureId"),
                AppId = ReadString(reader, "AppId"),
                Title = ReadString(reader, "Title"),
                RequestTypeId = ReadString(reader, "RequestTypeId"),
                Description = ReadString(reader, "Description"),
                RequestedBy = ReadString(reader, "RequestedBy"),
                CommunicatedBy = ReadString(reader, "CommunicatedBy"),
                DateRaised = ReadString(reader, "DateRaised"),
                PriorityId = ReadString(reader, "PriorityId"),
                ApprovalStatusId = ReadString(reader, "ApprovalStatusId"),
                StatusId = ReadString(reader, "StatusId"),
                StartDate = ReadString(reader, "StartDate"),
                EndDate = ReadString(reader, "EndDate"),
                TargetRelease = ReadString(reader, "TargetRelease"),
                LinksNotes = ReadString(reader, "LinksNotes")
            };
        }

        private static string ReadString(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
            {
                return string.Empty;
            }

            return Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture) ?? string.Empty;
        }

        #endregion
    }
}