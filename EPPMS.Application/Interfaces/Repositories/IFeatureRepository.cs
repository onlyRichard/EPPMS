using EPPMS.Application.DTOs.Feature;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface IFeatureRepository
    {
        Task<List<FeatureListResponseDTO>> GetFeaturesAsync(string? search = null, int? appId = null, int? priorityId = null, int? statusId = null, int? requestTypeId = null, bool isActive = true);
        Task<FeatureDetailsDTO?> GetFeatureByIdAsync(int featureId);
        Task<bool> CreateAsync(FeatureCreateDTO feature);
        Task<bool> UpdateAsync(FeatureUpdateDTO feature);
        Task<bool> DeleteAsync(int featureId, string updatedBy);
    }
}