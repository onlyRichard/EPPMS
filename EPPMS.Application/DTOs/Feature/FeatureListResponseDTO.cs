using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Feature
{
    public class FeatureListResponseDTO
    {
        public string FeatureId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
