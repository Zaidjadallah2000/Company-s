using Company_s.data;

namespace Company_s.Services
{
    public interface IReportService
    {
        Dictionary<string, int> Headcount();
        List<LeaveRequest> UpcomingApprovedLeaves(int NextDays);
    }
}