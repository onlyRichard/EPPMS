using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardStatusTotalDTO
    {
        public int Pipeline { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int UAT { get; set; }
        public int NotStarted { get; set; }
        public int OnHold { get; set; }
        public int TBD { get; set; }
        public int Other { get; set; }
        public int Total { get; set; }
    }
}
