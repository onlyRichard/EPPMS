using EPPMS.Application.DTOs.Bug;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface IBugRepository
    {
        Task<List<BugListItemDTO>> GetBugsAsync(int? bugId = null, int? appId = null, int? severityId = null, int? statusId = null, bool isActive = true, int? bugTypeId = null, CancellationToken cancellationToken = default);
        Task<BugDetailsDTO?> GetBugByIdAsync(int bugId, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(BugCreateDTO bug, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(BugUpdateDTO bug, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int bugId, string updatedBy, CancellationToken cancellationToken = default);
    }
}