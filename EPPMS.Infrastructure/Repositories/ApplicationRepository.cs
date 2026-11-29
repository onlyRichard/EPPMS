using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Application.Response;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EPPMS.Infrastructure.Repositories
{
    public sealed class ApplicationRepository : BaseRepository, IApplicationRepository
    {
        public ApplicationRepository(ISqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        #region Queries
        public async Task<List<ApplicationListResponseDTO>> GetApplicationsAsync(string? search = null, int? currentHealthId = null, bool isActive = true)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Application.Get, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@Search", search, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CurrentHealthId", currentHealthId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@IsActive", isActive, SqlDbType.Bit));
            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            List<ApplicationListResponseDTO> applications = [];
            while (await reader.ReadAsync())
            {
                applications.Add(
                    MapApplicationList(reader));
            }
            return applications;
        }


        public async Task<ApplicationDetailsResponseDTO?> GetApplicationByIdAsync(int appId)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Application.GetById, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));
            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapApplicationDetails(reader);
            }
            return null;
        }
        #endregion


        #region Commands
        public async Task<bool> CreateAsync(ApplicationCreateDTO application)
        {
            try
            {
                await using SqlConnection connection = await CreateConnectionAsync();
                await using SqlCommand command = new(StoredProcedureNames.Application.Create, connection);
                command.CommandType = CommandType.StoredProcedure;
                AddCreateParameters(command, application);
                object? result = await command.ExecuteScalarAsync();
                return result is bool success && success;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("An error occurred while creating the application.", ex);
            }
        }


        public async Task<bool> UpdateAsync(ApplicationUpdateDTO application)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Application.Update, connection);
            command.CommandType = CommandType.StoredProcedure;
            AddUpdateParameters(command, application);
            object? result = await command.ExecuteScalarAsync();
            return result is bool success && success;
        }


        public async Task<bool> DeleteAsync(int appId, string updatedBy)
        {
            await using SqlConnection connection = await CreateConnectionAsync();
            await using SqlCommand command = new(StoredProcedureNames.Application.Delete, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", appId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", updatedBy, SqlDbType.NVarChar));
            object? result = await command.ExecuteScalarAsync();
            return result is bool success && success;
        }

        #endregion


        #region Parameter Configuration
        private static void AddCreateParameters(SqlCommand command, ApplicationCreateDTO application)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@ApplicationModule", application.ApplicationModule, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", application.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@TechDetails", application.TechDetails, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ProductionUrl", application.ProductionUrl, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CurrentHealthId", application.CurrentHealthId, SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes", application.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CreatedBy", application.CreatedBy, SqlDbType.NVarChar));
        }


        private static void AddUpdateParameters(SqlCommand command, ApplicationUpdateDTO application)
        {
            command.Parameters.Add(DbParameterExtensions.Create("@AppId", int.Parse(application.AppId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@ApplicationModule", application.ApplicationModule, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@Description", application.Description, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@TechDetails", application.TechDetails, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@ProductionUrl", application.ProductionUrl, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@CurrentHealthId", Convert.ToInt32(application.CurrentHealthId), SqlDbType.Int));
            command.Parameters.Add(DbParameterExtensions.Create("@Notes", string.IsNullOrWhiteSpace(application.Notes) ? DBNull.Value : application.Notes, SqlDbType.NVarChar));
            command.Parameters.Add(DbParameterExtensions.Create("@UpdatedBy", application.UpdatedBy, SqlDbType.NVarChar));
        }

        #endregion


        #region Mapping

        private static ApplicationListResponseDTO MapApplicationList(SqlDataReader reader)
        {
            return new ApplicationListResponseDTO
            {
                AppId = reader["AppId"]?.ToString() ?? string.Empty,
                ApplicationModule = reader["ApplicationModule"]?.ToString() ?? string.Empty,
                TechDetails = reader["TechDetails"]?.ToString() ?? string.Empty,
                CurrentHealthId = reader["CurrentHealthId"]?.ToString() ?? string.Empty,
                CurrentHealth = reader["CurrentHealth"]?.ToString() ?? string.Empty
            };
        }


        private static ApplicationDetailsResponseDTO MapApplicationDetails(SqlDataReader reader)
        {
            return new ApplicationDetailsResponseDTO
            {
                AppId = reader["AppId"]?.ToString() ?? string.Empty,
                ApplicationModule = reader["ApplicationModule"]?.ToString() ?? string.Empty,
                Description = reader["Description"]?.ToString() ?? string.Empty,
                TechDetails = reader["TechDetails"]?.ToString() ?? string.Empty,
                ProductionUrl = reader["ProductionUrl"]?.ToString() ?? string.Empty,
                CurrentHealthId = reader["CurrentHealthId"]?.ToString() ?? string.Empty,
                Notes = reader["Notes"]?.ToString() ?? string.Empty
            };
        }

        #endregion
    }
}