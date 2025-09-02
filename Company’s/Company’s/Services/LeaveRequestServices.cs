using Company_s.data;
using Company_s.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{
    public class LeaveRequestServices : ILeaveRequestServices
    {
        public LeaveRequestServices(Context _context)
        {
            this.context = _context;
        }

        private readonly Context context;
        public event EventHandler<LeaveRequest> LeaveApproved;
        public string Submit(LeaveRequest request)
        {
            if (!context.Employees.Any(e => e.Id == request.EmployeeId))
                throw new ArgumentException("Employee does not exist");
            if (context.LeaveRequests.Any(l=>l.Id == request.Id)) 
                throw new ArgumentException("Leave Request Id already exist");
            if (context.LeaveRequests.Any(e => e.EmployeeId == request.EmployeeId &&
                e.Status != StatusLeaves.Rejected &&
                e.From <= request.To && request.From <= e.To))
            {
                throw new ArgumentException("Leave dates overlap with an existing request");
            }

            if (request.From <= DateOnly.FromDateTime(TimeHelper.GetCurrentTime()))
                throw new ArgumentException("Leave start date must be in the future");
            if(request.To<=request.From)
                throw new ArgumentException("Leave end date must be after start date");
            context.LeaveRequests.Add(request);
            return "success";

        }
        public bool Approve(int RequestId)
        {
           var request = context.LeaveRequests.FirstOrDefault(l => l.Id == RequestId);
            if(request == null) throw new ArgumentException("Leave request does not exist");
            if(request.Status != StatusLeaves.Pending) throw new ArgumentException("Only pending leave requests can be approved");
            request.Status = StatusLeaves.Approved;
            LeaveApproved?.Invoke(this, request);
            return true;
        }
        public bool Reject(int RequestId)
        {
            var request = context.LeaveRequests.FirstOrDefault(l => l.Id == RequestId);
            if (request == null) throw new ArgumentException("Leave request does not exist");
            if (request.Status != StatusLeaves.Pending) throw new ArgumentException("Only pending leave requests can be rejected");
            request.Status = StatusLeaves.Rejected;
            return true;
        }
        public IReadOnlyList<LeaveRequest> GetAll()
        {
            IReadOnlyList<LeaveRequest> Requests = context.LeaveRequests;
            return Requests;
        }


    }
}
