using EPPMS.Application.DTOs.Lookup;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ILookupService
    {
        Task<IReadOnlyList<LookupResponseDTO>> GetActionTypesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetComplexitiesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetCurrentHealthsAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetPrioritiesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetReleaseStatusesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetRequestTypesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetSeveritiesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetStatusesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetTechnologyAreasAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetTestingStatusesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetTypesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetApplicationAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetFeatureAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetFeatureAsync(int appid, CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetTechnicalModuleAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetTechnicalModuleAsync(int appid, CancellationToken cancellationToken);
        Task<IReadOnlyList<ModulesLookupResponseDTO>> GetBugAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<LookupResponseDTO>> GetApprovalStatusAsync(CancellationToken cancellationToken);
    }
}