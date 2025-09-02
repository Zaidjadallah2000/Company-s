using Company_s.data;
using Company_s.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{
    /// <summary>
    /// Service that manages employee attendance records, including check-in, check-out, and querying attendance history.
    /// </summary>
    public class AttendanceRecordServices : IAttendanceRecordServices
    {
        
        public AttendanceRecordServices(Context _context)
        {
            context = _context;
        }

        private readonly Context context;
        private readonly IShiftServices shiftServices;
        /// <summary>
        /// Records an employee's check-in for today if they have a shift assigned and have not already checked in
        /// </summary>
        /// <param name="employeeId">the id of the employee</param>
        /// <returns>"success" if the check in was successful</returns>
        /// <exception cref="ArgumentException">thrown if the employee dose not exist</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if there is no shift today, the employee already checked in, 
        /// or the check-in time is outside the shift hours.
        /// </exception>
        public string CheckIn(int employeeId)
        {
            if (!context.Employees.Any(e => e.Id == employeeId))
                throw new ArgumentException("Employee does not exist");
            var today = TimeHelper.GetCurrentTime();
            var todayShift = context.Shifts.FirstOrDefault(s =>
            s.EmployeeId == employeeId && s.Date.Date == today.Date);
            if (todayShift == null)
                throw new InvalidOperationException("No shift assigned for the employee today");
            var record = context.AttendanceRecord.FirstOrDefault(a => a.EmployeeId == employeeId && a.Date.Year == today.Year
            && a.Date.Month == today.Month
            && a.Date.Day == today.Day
            );
            if (record != null && record.CheckIn != null)
                throw new InvalidOperationException("Employee already checked in today");
            var now = TimeHelper.GetCurrentTime();
            if (now < todayShift.StartTime || now > todayShift.EndTime)
                throw new InvalidOperationException("Check-in time is outside the assigned shift hours");

            if (record == null)
            {
                record = new AttendanceRecord
                {
                    EmployeeId = employeeId,
                    Date = today,
                    CheckIn = now
                };
                context.AttendanceRecord.Add(record);
            }
            else
            {
                record.CheckIn = now;
            }
            return "success";
        }

        /// <summary>
        /// Records an employee's check-out for today if they have already checked in.
        /// </summary>
        /// <param name="employeeId">The ID of the employee.</param>
        /// <returns>"success" if the check-out was successful.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the employee has not checked in today, already checked out, 
        /// or the check-out time is outside the shift hours.
        /// </exception>

        public string CheckOut(int employeeId)
        {
            var today = TimeHelper.GetCurrentTime().Date;
            var record = context.AttendanceRecord.FirstOrDefault(r => r.EmployeeId == employeeId && r.Date == today);
            if (record == null || record.CheckIn == null)
                throw new InvalidOperationException("Employee has not checked in today");

            if (record.CheckOut != null)
                throw new InvalidOperationException("Employee already checked out today");

            var todayShift = context.Shifts.FirstOrDefault(s =>
            s.EmployeeId == employeeId && s.Date.Date == today);
            if (todayShift == null) throw new InvalidOperationException("Employee has not shift today");
            var now = TimeHelper.GetCurrentTime();
            if (now < todayShift.StartTime || now > todayShift.EndTime)
                throw new InvalidOperationException("Check-out time is outside the assigned shift hours");

            record.CheckOut = now;
            return "success";
        }

        /// <summary>
        /// Retrieves all attendance records for a specific employee within a given date range.
        /// </summary>
        /// <param name="EmployeeId">The ID of the employee.</param>
        /// <param name="StartDate">Start of the period.</param>
        /// <param name="EndDate">End of the period.</param>
        /// <returns>A read-only list of attendance records within the given period.</returns>
        /// <exception cref="ArgumentException">Thrown if the employee does not exist.</exception>
        public IReadOnlyList<AttendanceRecord> GetAll(int EmployeeId,DateTime StartDate, DateTime EndDate)
        {
            if (!context.Employees.Any(e => e.Id == EmployeeId))
                throw new ArgumentException("Employee does not exist");
                IReadOnlyList<AttendanceRecord> attendanceList = context.AttendanceRecord.
                Where(a=>a.EmployeeId == EmployeeId
                && a.Date.Date >= StartDate.Date 
                && a.Date.Date <= EndDate.Date
                ).ToList() ;
            
            return attendanceList;
        }

     
    }
}
