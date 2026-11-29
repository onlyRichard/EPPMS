using System;
using System.Collections.Generic;
using System.Text;


namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleListResponseDTO
    {
        public string TechModuleId { get; set; } = string.Empty;
        public string TechModule { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}

