using Company_s.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{
    public class ShiftServices : IShiftServices
    {
        public ShiftServices(Context _context)
        {
            context = _context;
        }
        private readonly Context context;

        public string Assign(Shift shift)
        {
            if (!context.Employees.Any(e => e.Id == shift.EmployeeId))
            {
                throw new ArgumentException("EmployeeId does not exist");
            }
            if (shift.StartTime >= shift.EndTime)
            {
                throw new ArgumentException("Start time must be before end time");
            }

            var employeeDailyShifts = context.Shifts
             .Where(item => item.EmployeeId == shift.EmployeeId
                && item.Date.Date == shift.Date.Date
                ).ToList();
            foreach (var item in employeeDailyShifts)
            {
                if (shift.StartTime < item.EndTime && shift.EndTime > item.StartTime)
                    throw new ArgumentException("This shift overlaps with an existing shift for the employee");
            }
            context.Shifts.Add(shift);
            return "success";
        }

        public IReadOnlyList<Shift> GetAll()
        {
            IReadOnlyList<Shift> shiftList = context.Shifts;
            return shiftList;
        }
    }
}
