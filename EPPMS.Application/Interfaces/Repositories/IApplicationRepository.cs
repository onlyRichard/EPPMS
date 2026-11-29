using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Application.Response;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface IApplicationRepository
    {
        #region Queries
        Task<List<ApplicationListResponseDTO>> GetApplicationsAsync(string? search = null, int? currentHealthId = null, bool isActive = true);
        Task<ApplicationDetailsResponseDTO?> GetApplicationByIdAsync(int appId);
        #endregion

        #region Commands
        Task<bool> CreateAsync(ApplicationCreateDTO application);
        Task<bool> UpdateAsync(ApplicationUpdateDTO application);
        Task<bool> DeleteAsync(int appId, string updatedBy);
        #endregion
    }
}