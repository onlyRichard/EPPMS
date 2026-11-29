using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Application.Response;

namespace EPPMS.Application.Interfaces.Services
{
    public interface IApplicationService
    {
        #region Queries
        Task<List<ApplicationListResponseDTO>> GetApplicationsAsync(string? search = null, int? currentHealthId = null, bool isActive = true);
        Task<ApplicationDetailsResponseDTO> GetApplicationDetailsAsync(int appId);
        #endregion

        #region Commands
        Task<bool> CreateApplicationAsync(ApplicationCreateDTO application);
        Task<bool> UpdateApplicationAsync(ApplicationUpdateDTO application);
        Task<bool> DeleteApplicationAsync(int appId, string updatedBy);
        #endregion
    }
}