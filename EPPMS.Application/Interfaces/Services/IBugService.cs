using EPPMS.Application.DTOs.Bug;

namespace EPPMS.Application.Interfaces.Services
{
    public interface IBugService
    {
        #region Queries

        Task<List<BugDetailsDTO>> GetBugsAsync(
            int? bugId = null,
            int? appId = null,
            int? severityId = null,
            int? priorityId = null,
            int? statusId = null,
            bool isActive = true);

        Task<BugDetailsDTO> GetBugDetailsAsync(int bugId);

        #endregion

        #region Commands

        Task<bool> CreateBugAsync(BugCreateDTO bug);

        Task<bool> UpdateBugAsync(BugUpdateDTO bug);

        Task<bool> DeleteBugAsync(int bugId, string updatedBy);

        #endregion
    }
}