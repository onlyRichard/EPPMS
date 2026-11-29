using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Application.Response
{
    public sealed class ApplicationListResponseDTO
    {
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string TechDetails { get; set; } = string.Empty;
        public string CurrentHealthId { get; set; } = string.Empty;
        public string CurrentHealth { get; set; } = string.Empty;
    }
}
