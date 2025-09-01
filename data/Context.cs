    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Company_s.data
    {
        public class Context
        {

            public List<Employee> Employees { get; set; } = new();
            public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
            public List<LeaveRequest> LeaveRequests { get; set; } = new();
            public  List<Position> Positions { get; set; } = new ();
            public List<Department> Departments { get; set; } = new();
            public List<Shift> Shifts { get; set; } = new ();
            public List<AttendanceRecord> AttendanceRecord { get; set; } = new();



    }
}
