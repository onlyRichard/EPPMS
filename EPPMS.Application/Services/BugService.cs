using EPPMS.Application.DTOs.Bug;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Application.Interfaces.Services;

namespace EPPMS.Application.Services
{
    public sealed class BugService : IBugService
    {
        #region Fields

        private readonly IBugRepository _bugRepository;

        #endregion

        #region Constructor

        public BugService(IBugRepository bugRepository)
        {
            _bugRepository = bugRepository;
        }

        #endregion

        #region Queries

        public Task<List<BugListItemDTO>> GetBugsAsync(int? bugId = null, int? appId = null, int? severityId = null, int? statusId = null, bool isActive = true, int? bugTypeId = null, CancellationToken cancellationToken = default)
        {
            return _bugRepository.GetBugsAsync(bugId, appId, severityId, statusId, isActive, bugTypeId, cancellationToken);
        }

        public async Task<BugDetailsDTO> GetBugDetailsAsync(int bugId, CancellationToken cancellationToken = default)
        {
            BugDetailsDTO? bug = await _bugRepository.GetBugByIdAsync(bugId, cancellationToken);
            if (bug is null)
            {
                throw new NotFoundException($"Bug '{bugId}' was not found.");
            }
            return bug;
        }

        #endregion

        #region Commands

        public Task<bool> CreateBugAsync(BugCreateDTO bug, CancellationToken cancellationToken = default)
        {
            return _bugRepository.CreateAsync(bug, cancellationToken);
        }

        public Task<bool> UpdateBugAsync(BugUpdateDTO bug, CancellationToken cancellationToken = default)
        {
            return _bugRepository.UpdateAsync(bug, cancellationToken);
        }

        public Task<bool> DeleteBugAsync(int bugId, string updatedBy, CancellationToken cancellationToken = default)
        {
            return _bugRepository.DeleteAsync(bugId, updatedBy, cancellationToken);
        }

        #endregion
    }
}