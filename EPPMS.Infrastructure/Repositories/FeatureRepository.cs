using EPPMS.Application.DTOs.Feature;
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

    public sealed class FeatureRepository : BaseRepository, IFeatureRepository
    {
        public FeatureRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<List<FeatureDetailsDTO>> GetFeaturesAsync(string? search = null,int? appId = null,int? priorityId = null,int? statusId = null,int? requestTypeId = null,bool isActive = true)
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
            List<FeatureDetailsDTO> features = [];
            while (await reader.ReadAsync())
            {
                features.Add(MapFeature(reader));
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
                return MapFeature(reader);
            }

            return null;
        }
        #endregion

        #region Commands
        public async Task<bool> CreateAsync(FeatureCreateDTO feature)
        {
            //feature.FeatureId = int.Newint();
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Create, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCreateParameters(command, feature);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateAsync(FeatureUpdateDTO feature)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, feature);
            return await command.ExecuteNonQueryAsync() > 0;
        }



        public async Task<bool> DeleteAsync(int featureId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Feature.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", featureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", updatedBy, SqlDbType.NVarChar));
            return await command.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Private Methods
        private static void AddCreateParameters(SqlCommand command, FeatureCreateDTO feature)
        {
            //command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", feature.FeatureId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", feature.AppId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Title", feature.Title, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RequestTypeId", feature.RequestTypeId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", feature.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RequestedBy", feature.RequestedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@DateRaised", feature.DateRaised, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", feature.PriorityId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UsersImpacted", feature.UsersImpacted, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@InitialTechAssessment", feature.InitialTechAssessment, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatusId", feature.ApprovalStatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApproveBy", String.IsNullOrEmpty(feature.ApprovedBy) ? "" : feature.ApprovedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId",  feature.StatusId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TargetRelease", feature.TargetRelease, SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@LinksNotes", feature.LinksNotes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CreatedBy", feature.CreatedBy, SqlDbType.NVarChar));
        }

        private static void AddUpdateParameters(SqlCommand command, FeatureUpdateDTO feature)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@FeatureId", int.Parse(feature.FeatureId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", int.Parse(feature.AppId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Title", feature.Title, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RequestTypeId", Convert.ToInt32(feature.RequestTypeId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", string.IsNullOrWhiteSpace(feature.Description) ? DBNull.Value : feature.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@RequestedBy", feature.RequestedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@DateRaised", DateTime.Parse(feature.DateRaised), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@BusinessNeed", string.IsNullOrWhiteSpace(feature.BusinessNeed) ? DBNull.Value : feature.BusinessNeed, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ExpectedValue", string.IsNullOrWhiteSpace(feature.ExpectedValue) ? DBNull.Value : feature.ExpectedValue, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@PriorityId", Convert.ToInt32(feature.PriorityId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UsersImpacted", Convert.ToInt32(feature.UsersImpacted), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@InitialTechAssessment", string.IsNullOrWhiteSpace(feature.InitialTechAssessment) ? DBNull.Value : feature.InitialTechAssessment, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApprovalStatusId", Convert.ToInt32(feature.ApprovalStatusId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@StatusId", Convert.ToInt32(feature.StatusId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@TargetRelease", string.IsNullOrWhiteSpace(feature.TargetRelease) ? DBNull.Value : DateTime.Parse(feature.TargetRelease), SqlDbType.Date));
            command.Parameters.Add(DbParameterExtensions.Create("@LinksNotes", string.IsNullOrWhiteSpace(feature.LinksNotes) ? DBNull.Value : feature.LinksNotes,  SqlDbType.NVarChar)); command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", feature.UpdatedBy, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ApproveBy", String.IsNullOrEmpty(feature.ApproveBy) ? "" : feature.ApproveBy, SqlDbType.NVarChar));
        }
        #endregion

        #region Mapping
        private static FeatureDetailsDTO MapFeature(SqlDataReader reader)
        {
                                                                                                                                                                              
            return new FeatureDetailsDTO
            {
                FeatureId = reader["FeatureId"]?.ToString() ?? string.Empty,
                AppId = reader["AppId"]?.ToString() ?? string.Empty,
                ApplicationModule = reader["ApplicationModule"]?.ToString() ?? string.Empty,
                Title = reader["Title"]?.ToString() ?? string.Empty,
                RequestTypeId = reader["RequestTypeId"]?.ToString() ?? string.Empty,
                RequestType = reader["RequestType"]?.ToString() ?? string.Empty,
                Description = reader["Description"]?.ToString() ?? string.Empty,
                RequestedBy = reader["RequestedBy"]?.ToString() ?? string.Empty,
                DateRaised = reader["DateRaised"]?.ToString() ?? string.Empty,
                //BusinessNeed = reader["BusinessNeed"]?.ToString() ?? string.Empty,
                //ExpectedValue = reader["ExpectedValue"]?.ToString() ?? string.Empty,
                PriorityId = reader["PriorityId"]?.ToString() ?? string.Empty,
                Priority = reader["Priority"]?.ToString() ?? string.Empty,
                UsersImpacted = reader["UsersImpacted"]?.ToString() ?? string.Empty,
                InitialTechAssessment = reader["InitialTechAssessment"]?.ToString() ?? string.Empty,
                ApprovalStatusId = reader["ApprovalStatusId"]?.ToString() ?? string.Empty,
                ApprovalStatus = reader["ApprovalStatus"]?.ToString() ?? string.Empty,
                ApproveBy = reader["ApproveBy"]?.ToString() ?? string.Empty,
                StatusId = reader["StatusId"]?.ToString() ?? string.Empty,
                Status = reader["Status"]?.ToString() ?? string.Empty,
                TargetRelease = reader["TargetRelease"]?.ToString() ?? string.Empty,
                LinksNotes = reader["LinksNotes"]?.ToString() ?? string.Empty,
                CreatedBy = reader["CreatedBy"]?.ToString() ?? string.Empty,
                CreatedDateTime = reader["CreatedDateTime"]?.ToString() ?? string.Empty,
                UpdatedBy = reader["UpdatedBy"]?.ToString() ?? string.Empty,
                UpdatedDateTime = reader["UpdatedDateTime"]?.ToString() ?? string.Empty,
                IsActive = reader["IsActive"]?.ToString() ?? string.Empty
            };
        }
        #endregion
    }
}
