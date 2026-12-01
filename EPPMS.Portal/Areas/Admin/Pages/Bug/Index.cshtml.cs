
using EPPMS.Application.DTOs.Bug;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Bug
{
    [Authorize]
    public class IndexModel(IBugService bugService, ILookupService lookupService, ICurrentUserService currentUserService, ILogger<IndexModel> logger) : PageModel
    {
        #region Properties

        public List<BugListItemDTO> Bug { get; private set; } = [];
        public IReadOnlyList<ModulesLookupResponseDTO> Applications { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Severities { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Statuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> ReleaseStatuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> TestingStatuses { get; private set; } = [];
        public IReadOnlyList<LookupResponseDTO> Types { get; private set; } = [];

        #endregion

        #region Queries

        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            try
            {
                Bug = await bugService.GetBugsAsync(cancellationToken: cancellationToken);
                await LoadLookupsAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load Bugs and Enhancements.");
                TempData["Error"] = "Failed to load Bugs and Enhancements.";
                Bug = [];
            }
        }

        public async Task<IActionResult> OnGetDetailsAsync(int id, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return Failure("Invalid Bug ID.", 400);
            }
            try
            {
                BugDetailsDTO bug = await bugService.GetBugDetailsAsync(id, cancellationToken);
                return new JsonResult(bug);
            }
            catch (NotFoundException)
            {
                return Failure("Bug was not found.", 404);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load Bug {BugId}.", id);
                return Failure("Failed to load bug details.", 500);
            }
        }

        #endregion

        #region Commands

        public async Task<IActionResult> OnPostCreateAsync(BugCreateDTO request, CancellationToken cancellationToken)
        {
            ModelState.Remove(nameof(BugCreateDTO.CreatedBy));
            ModelState.Remove($"request.{nameof(BugCreateDTO.CreatedBy)}");
            request.CreatedBy = currentUserService.MSID;
            ValidateBug(request.AppId, request.BugTypeId, request.BugTitle, request.Description, request.ReportedDate, request.SeverityId, request.StatusId, request.AssignedTo, request.StartDate, request.EndDate, request.EstimatedEffort, request.ActualEffort);
            ValidateLengths(request.BugTitle, request.NumberOfUsersImpacted, request.ReportedBy, request.AssignedTo);
            return await ExecuteAsync(() => bugService.CreateBugAsync(request, cancellationToken), "Bug created successfully.", cancellationToken);
        }

        public async Task<IActionResult> OnPostUpdateAsync(BugUpdateDTO request, CancellationToken cancellationToken)
        {
            ModelState.Remove(nameof(BugUpdateDTO.UpdatedBy));
            ModelState.Remove($"request.{nameof(BugUpdateDTO.UpdatedBy)}");
            request.UpdatedBy = currentUserService.MSID;
            if (request.BugId <= 0)
            {
                ModelState.AddModelError(nameof(request.BugId), "Invalid Bug ID.");
            }
            ValidateBug(request.AppId, request.BugTypeId, request.BugTitle, request.Description, request.ReportedDate, request.SeverityId, request.StatusId, request.AssignedTo, request.StartDate, request.EndDate, request.EstimatedEffort, request.ActualEffort);
            ValidateLengths(request.BugTitle, request.NumberOfUsersImpacted, request.ReportedBy, request.AssignedTo);
            return await ExecuteAsync(() => bugService.UpdateBugAsync(request, cancellationToken), "Bug updated successfully.", cancellationToken);
        }

        public async Task<IActionResult> OnPostDeleteAsync(int bugId, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || bugId <= 0)
            {
                return Failure("Invalid Bug ID.", 400);
            }
            return await ExecuteAsync(() => bugService.DeleteBugAsync(bugId, currentUserService.MSID, cancellationToken), "Bug deleted successfully.", cancellationToken);
        }

        #endregion

        #region Validation

        private void ValidateBug(int appId, int bugTypeId, string bugTitle, string description, DateTime? reportedDate, int severityId, int statusId, string? assignedTo, DateTime? startDate, DateTime? endDate, decimal? estimatedEffort, decimal? actualEffort)
        {
            if (appId <= 0)
                ModelState.AddModelError("AppId", "Application is required.");
            if (bugTypeId is not (1 or 2))
                ModelState.AddModelError("BugTypeId", "Type is required.");
            if (string.IsNullOrWhiteSpace(bugTitle))
                ModelState.AddModelError("BugTitle", "Bug Title is required.");
            if (string.IsNullOrWhiteSpace(description))
                ModelState.AddModelError("Description", "Description is required.");
            if (!reportedDate.HasValue)
                ModelState.AddModelError("ReportedDate", "Reported Date is required.");
            if (severityId <= 0)
                ModelState.AddModelError("SeverityId", "Severity is required.");
            if (statusId <= 0)
                ModelState.AddModelError("StatusId", "Status is required.");
            if (statusId == 2 && string.IsNullOrWhiteSpace(assignedTo))
                ModelState.AddModelError("AssignedTo", "Assigned To is required for In Progress.");
            if ((statusId is 2 or 5 || endDate.HasValue) && !startDate.HasValue)
                ModelState.AddModelError("StartDate", "Start Date is required.");
            if (statusId == 5 && !endDate.HasValue)
                ModelState.AddModelError("EndDate", "End Date is required for Completed.");
            if (startDate.HasValue && endDate.HasValue && endDate.Value.Date < startDate.Value.Date)
                ModelState.AddModelError("EndDate", "End Date cannot precede Start Date.");
            if (estimatedEffort.HasValue && (estimatedEffort.Value < 0 || estimatedEffort.Value > 99999999.99m))
                ModelState.AddModelError("EstimatedEffort", "Estimated Effort must be between 0 and 99999999.99.");
            if (actualEffort.HasValue && (actualEffort.Value < 0 || actualEffort.Value > 99999999.99m))
                ModelState.AddModelError("ActualEffort", "Actual Effort must be between 0 and 99999999.99.");
        }

        private void ValidateLengths(string? bugTitle, string? numberOfUsersImpacted, string? reportedBy, string? assignedTo)
        {
            if (bugTitle?.Length > 250)
                ModelState.AddModelError("BugTitle", "Bug Title cannot exceed 250 characters.");
            if (numberOfUsersImpacted?.Length > 100)
                ModelState.AddModelError("NumberOfUsersImpacted", "Number of Users Impacted cannot exceed 100 characters.");
            if (reportedBy?.Length > 32)
                ModelState.AddModelError("ReportedBy", "Reported By cannot exceed 32 characters.");
            if (assignedTo?.Length > 32)
                ModelState.AddModelError("AssignedTo", "Assigned To cannot exceed 32 characters.");
        }

        #endregion

        #region Helpers

        private async Task LoadLookupsAsync(CancellationToken cancellationToken)
        {
            Applications = await lookupService.GetApplicationAsync(cancellationToken);
            Severities = await lookupService.GetSeveritiesAsync(cancellationToken);
            Statuses = await lookupService.GetStatusesAsync(cancellationToken);
            ReleaseStatuses = await lookupService.GetReleaseStatusesAsync(cancellationToken);
            TestingStatuses = await lookupService.GetTestingStatusesAsync(cancellationToken);
            Types = await lookupService.GetTypesAsync(cancellationToken);
        }

        private async Task<IActionResult> ExecuteAsync(Func<Task<bool>> operation, string successMessage, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage).ToArray());
                return new JsonResult(new { success = false, message = "Please check the required fields.", errors }) { StatusCode = 400 };
            }
            if (string.IsNullOrWhiteSpace(currentUserService.MSID))
            {
                return Failure("Current user could not be identified.", 401);
            }
            try
            {
                bool success = await operation();
                if (!success)
                {
                    return Failure("The operation could not be completed.", 400);
                }
                return new JsonResult(new { success = true, message = successMessage });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to complete Bug operation.");
                return Failure("Unable to complete the operation. Please verify the supplied information.", 400);
            }
        }

        private static JsonResult Failure(string message, int statusCode)
        {
            return new JsonResult(new { success = false, message }) { StatusCode = statusCode };
        }

        #endregion
    }
}
