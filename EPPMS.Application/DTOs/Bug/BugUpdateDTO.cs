using System;

namespace EPPMS.Application.DTOs.Bug
{
    public class BugUpdateDTO
    {
        public string BugId { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string BugTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ? NumberOfUsersImpacted { get; set; } 
        public string ReportedBy { get; set; } = string.Empty;
        public string ReportedDate { get; set; } = string.Empty;
        public string SeverityId { get; set; } = string.Empty;
        public string PriorityId { get; set; } = string.Empty;
        public string ? UserBusinessImpact { get; set; } = string.Empty;
        public string ? ReproductionSteps { get; set; } 
        public string ? RootCause { get; set; } 
        public string ? AssignedTo { get; set; }
        public string StatusId { get; set; } = string.Empty;
        public string ? WorkaroundAvailable { get; set; } 
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
        public string ? ReleaseDate { get; set; } = string.Empty;
        public string ReleaseStatusId { get; set; } = string.Empty;
        public string ? EstimatedEffort { get; set; } = string.Empty;
        public string ? ActualEffort { get; set; } = string.Empty;
        public string TestingStatusId { get; set; } = string.Empty;
        public string ProductionDeploymentDate { get; set; } = string.Empty;
        public string ? CommentsUpdates { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string BugTypeId { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReleaseStatus { get; set; } = string.Empty;
        public string TestingStatus { get; set; } = string.Empty;
    }
}