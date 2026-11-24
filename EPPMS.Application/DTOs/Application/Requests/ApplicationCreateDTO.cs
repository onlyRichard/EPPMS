using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Application.Requests
{
    public class ApplicationCreateDTO
    {
        public int AppId { get; set; }
        public string ApplicationModule { get; set; } = string.Empty;
        public string ? Description { get; set; }
        public string TechDetails { get; set; }
        public string ? ProductionUrl { get; set; }
        public int CurrentHealthId { get; set; }
        public string? Notes { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
