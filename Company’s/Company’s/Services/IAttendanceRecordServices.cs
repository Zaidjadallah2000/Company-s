using Company_s.data;

namespace Company_s.Services
{
    public interface IAttendanceRecordServices
    {
        string CheckIn(int EmployeeId);
        string CheckOut(int EmployeeId);
        IReadOnlyList<AttendanceRecord> GetAll(int EmployeeId, DateTime StartDate, DateTime EndDate);
    }
}