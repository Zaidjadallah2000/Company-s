using Company_s.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Company_s.Services
{
    public class ReportService : IReportService
    {
        public ReportService(
            Context _context)
        {
           
            context = _context;
        }
        
        //IDepartmentServices DepartmentServices =new DepartmentServices();
        private readonly IDepartmentServices DepartmentServices;
        private readonly IAttendanceRecordServices attendanceRecordServices;
        private readonly ILeaveRequestServices leaveRequestServices;
        private readonly IEmployeeServices employeeServices;
        private readonly Context context;

        public Dictionary<string, int> Headcount()
        {

            var employees = context.Employees
            .Where(e => e.Status == Status.Active);

            var departments = context.Departments;

            var result = employees
                .Join(
                    departments,
                    emp => emp.DepartmentId,
                    dept => dept.Id,
                    (emp, dept) => new { emp, dept }
                )
                .GroupBy(x => x.dept.Name)
                .ToDictionary(g => g.Key, g => g.Count());
            return result;

        }

        public List<LeaveRequest> UpcomingApprovedLeaves(int NextDays)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly endDate = today.AddDays(NextDays);
            var upcomingApprovedLeaves = context.LeaveRequests
    .Where(lr => lr.Status == StatusLeaves.Approved &&
                 lr.From >= today &&
                 lr.From <= today.AddDays(NextDays))
    .ToList();
            return upcomingApprovedLeaves;
        }

    }
}
