
using EPPMS.Application.DTOs.TechnicalModule;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface ITechnicalModuleRepository
    {
        Task<List<TechnicalModuleListResponseDTO>> GetTechnicalModulesAsync(int? techModuleId = null, int? technologyAreaId = null, int? priorityId = null, int? statusId = null, bool isActive = true, CancellationToken cancellationToken = default);
        Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleByIdAsync(int techModuleId, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(TechnicalModuleCreateDTO technicalModule, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(TechnicalModuleUpdateDTO technicalModule, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int techModuleId, string updatedBy, CancellationToken cancellationToken = default);
    }
}
