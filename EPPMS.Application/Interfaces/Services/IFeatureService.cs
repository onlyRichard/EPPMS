using EPPMS.Application.DTOs.Feature;

namespace EPPMS.Application.Interfaces.Services
{
    public interface IFeatureService
    {
        #region Queries
        Task<List<FeatureListResponseDTO>> GetFeaturesAsync(string? search = null, int? appId = null, int? priorityId = null, int? statusId = null, int? requestTypeId = null, bool isActive = true);
        Task<FeatureDetailsDTO> GetFeatureDetailsAsync(int featureId);
        #endregion

        #region Commands
        Task<bool> CreateFeatureAsync(FeatureCreateDTO feature);
        Task<bool> UpdateFeatureAsync(FeatureUpdateDTO feature);
        Task<bool> DeleteFeatureAsync(int featureId, string updatedBy);
        #endregion
    }
}