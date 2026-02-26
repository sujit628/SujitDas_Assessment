using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeLeaveManagementSystem.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
        public int RejectedLeaves { get; set; }

        public string SelectedStatus { get; set; }

        public List<LeaveDetail> LeaveList { get; set; }
    }
}