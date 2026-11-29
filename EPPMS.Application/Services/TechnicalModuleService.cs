
using EPPMS.Application.DTOs.TechnicalModule;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Application.Interfaces.Services;

namespace EPPMS.Application.Services
{
    public sealed class TechnicalModuleService : ITechnicalModuleService
    {
        private readonly ITechnicalModuleRepository _technicalModuleRepository;

        public TechnicalModuleService(ITechnicalModuleRepository technicalModuleRepository)
        {
            ArgumentNullException.ThrowIfNull(technicalModuleRepository);
            _technicalModuleRepository = technicalModuleRepository;
        }

        #region Queries
        public Task<List<TechnicalModuleListResponseDTO>> GetTechnicalModulesAsync(int? techModuleId = null, int? technologyAreaId = null, int? priorityId = null, int? statusId = null, bool isActive = true, CancellationToken cancellationToken = default)
        {
            return _technicalModuleRepository.GetTechnicalModulesAsync(techModuleId, technologyAreaId, priorityId, statusId, isActive, cancellationToken);
        }

        public async Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleDetailsAsync(int techModuleId, CancellationToken cancellationToken = default)
        {
            var technicalModule = await _technicalModuleRepository.GetTechnicalModuleByIdAsync(techModuleId, cancellationToken);
            if (technicalModule is null)
            {
                throw new NotFoundException($"Technical Module '{techModuleId}' was not found.");
            }
            return technicalModule;
        }
        #endregion

        #region Commands
        public Task<bool> CreateTechnicalModuleAsync(TechnicalModuleCreateDTO technicalModule, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(technicalModule);
            return _technicalModuleRepository.CreateAsync(technicalModule, cancellationToken);
        }

        public Task<bool> UpdateTechnicalModuleAsync(TechnicalModuleUpdateDTO technicalModule, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(technicalModule);
            return _technicalModuleRepository.UpdateAsync(technicalModule, cancellationToken);
        }

        public Task<bool> DeleteTechnicalModuleAsync(int techModuleId, string updatedBy, CancellationToken cancellationToken = default)
        {
            return _technicalModuleRepository.DeleteAsync(techModuleId, updatedBy, cancellationToken);
        }
        #endregion
    }
}
