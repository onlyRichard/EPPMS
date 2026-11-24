using EPPMS.Application.DTOs.TechnicalModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ITechnicalModuleService
    {
        Task<List<TechnicalModuleDetailsDTO>> GetTechnicalModulesAsync(
            int? techModuleId = null,
            int? technologyAreaId = null,
            int? priorityId = null,
            int? statusId = null,
            bool isActive = true);
        Task<TechnicalModuleDetailsDTO?> GetTechnicalModuleDetailsAsync(int techModuleId);
        Task<bool> CreateTechnicalModuleAsync(TechnicalModuleCreateDTO technicalModule);
        Task<bool> UpdateTechnicalModuleAsync(TechnicalModuleUpdateDTO technicalModule);
        Task<bool> DeleteTechnicalModuleAsync(int techModuleId, string updatedBy);
    }
}
