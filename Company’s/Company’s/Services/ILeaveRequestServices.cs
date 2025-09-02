using Company_s.data;

namespace Company_s.Services
{
    public interface ILeaveRequestServices
    {
        event EventHandler<LeaveRequest> LeaveApproved;

        string Submit(LeaveRequest request);
        IReadOnlyList<LeaveRequest> GetAll();
        bool Approve(int RequestId);
        bool Reject(int RequestId);
    }
}