
using EPPMS.Application.DTOs.TechnicalModule;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ITechnicalModuleService
    {
        Task<List<TechnicalModuleListResponseDTO>> GetTechnicalModulesAsync(int? techModuleId = null, int? technologyAreaId = null, int? priorityId = null, int? statusId = null, bool isActive = true, CancellationToken cancellationToken = default);
        Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleDetailsAsync(int techModuleId, CancellationToken cancellationToken = default);
        Task<bool> CreateTechnicalModuleAsync(TechnicalModuleCreateDTO technicalModule, CancellationToken cancellationToken = default);
        Task<bool> UpdateTechnicalModuleAsync(TechnicalModuleUpdateDTO technicalModule, CancellationToken cancellationToken = default);
        Task<bool> DeleteTechnicalModuleAsync(int techModuleId, string updatedBy, CancellationToken cancellationToken = default);
    }
}
