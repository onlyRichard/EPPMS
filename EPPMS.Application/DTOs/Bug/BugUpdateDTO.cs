using System;

namespace EPPMS.Application.DTOs.Bug
{
    public class BugUpdateDTO
    {
        public int BugId { get; set; }
        public int AppId { get; set; }
        public int BugTypeId { get; set; }
        public string BugTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? NumberOfUsersImpacted { get; set; }
        public string? ReportedBy { get; set; }
        public DateTime? ReportedDate { get; set; }
        public int SeverityId { get; set; }
        public string? ReproductionSteps { get; set; }
        public string? AssignedTo { get; set; }
        public int StatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleaseStatusId { get; set; }
        public decimal? EstimatedEffort { get; set; }
        public decimal? ActualEffort { get; set; }
        public int? TestingStatusId { get; set; }
        public string? CommentsUpdates { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }
}