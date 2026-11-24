using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.OngoingTask
{
    public class OngoingTaskUpdateDTO
    {
        public int OngoingTaskId { get; set; }
        public int AppId { get; set; }
        public int TypeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int SeverityId { get; set; }
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? CommentsUpdates { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
