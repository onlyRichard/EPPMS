using EPPMS.Application.DTOs.Bug;

namespace EPPMS.Application.Interfaces.Services
{
    public interface IBugService
    {
        #region Queries

        Task<List<BugListItemDTO>> GetBugsAsync(int? bugId = null, int? appId = null, int? severityId = null, int? statusId = null, bool isActive = true, int? bugTypeId = null, CancellationToken cancellationToken = default);
        Task<BugDetailsDTO> GetBugDetailsAsync(int bugId, CancellationToken cancellationToken = default);

        #endregion

        #region Commands

        Task<bool> CreateBugAsync(BugCreateDTO bug, CancellationToken cancellationToken = default);
        Task<bool> UpdateBugAsync(BugUpdateDTO bug, CancellationToken cancellationToken = default);
        Task<bool> DeleteBugAsync(int bugId, string updatedBy, CancellationToken cancellationToken = default);

        #endregion
    }
}