using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Task
{
    public class TaskListItemDTO
    {
        public string Title { get; set; } = string.Empty;
        public string FeatureId { get; set; } = string.Empty;
        public string TechnicalId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string TaskId { get; set; } = string.Empty;
        public string AppId { get; set; }
        public string Application { get; set; }
    }
}
