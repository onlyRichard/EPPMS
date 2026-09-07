using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardBugStatusDTO
    {
        public int Pipeline { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int UAT { get; set; }
        public int Total { get; set; }
    }
}
