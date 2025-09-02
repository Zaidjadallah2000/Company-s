using Company_s.data;
using Company_s.Helpers;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Menu
{
    public class LeaveRequestMenu
    {
        private readonly ILeaveRequestServices leaveRequestServices;

        public LeaveRequestMenu(ILeaveRequestServices _leaveRequestServices)
        {
            leaveRequestServices = _leaveRequestServices;
        }
        public void Show()
        {
            leaveRequestServices.LeaveApproved += LeaveRequestServices_LeaveApproved;
            while (true)
            {
                Console.WriteLine("Leave Request Menu :");
                Console.WriteLine("1.Submit");
                Console.WriteLine("2.Approve");
                Console.WriteLine("3.Reject");
                Console.WriteLine("4.List Of Leave Request");
                Console.WriteLine("5.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 5) break;
                switch (choice)
                {
                    case 1: Console.Clear(); SubmitLeaveRequest(); break;
                    case 2: Console.Clear(); ApprovedLeaveRequest(); break;
                    case 3: Console.Clear(); RejectedLeaveRequest(); break;
                    case 4: Console.Clear(); GetALLLeaveRequest(); break;
                }
            }
        }

        private void LeaveRequestServices_LeaveApproved(object? sender, LeaveRequest e)
        {
            Console.WriteLine($"Leave Request #{e.Id} for Employee {e.EmployeeId} from {e.From} to {e.To} ({e.Type}) has been approved");
        }

        private void SubmitLeaveRequest()
        {
            var id = InputHelper.Prompt<int>("Enter Id");
            var employeeId = InputHelper.Prompt<int>("Enter Employee Id");
            var from = InputHelper.Prompt<DateOnly>("Enter From Date");
            var to = InputHelper.Prompt<DateOnly>("Enter From To");
            var type = InputHelper.Prompt<string>("Enter Type");
            LeaveRequest request = new LeaveRequest()
            {
                Id = id,
                EmployeeId = employeeId,
                From = from,
                To = to,
                Type = type,
                Status = StatusLeaves.Pending
            };
            try
            {
                leaveRequestServices.Submit(request);
                Console.WriteLine("Leave request submitted successfully and is now pending approval");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void ApprovedLeaveRequest()
        {
            var requestId = InputHelper.Prompt<int>("Please enter the Leave Request Id to approve");
            try
            {
                leaveRequestServices.Approve(requestId);
                Console.WriteLine($"Leave request {requestId} has been approved successfully");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void RejectedLeaveRequest()
        {
            var requestId = InputHelper.Prompt<int>("Please enter the Leave Request Id to Reject");
            try
            {
                leaveRequestServices.Reject(requestId);
                Console.WriteLine($"Leave request {requestId} has been Reject successfully");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void GetALLLeaveRequest()
        {
            foreach (var item in leaveRequestServices.GetAll())
            {
                Console.WriteLine($"Id : {item.Id}  /  Employee Id : {item.EmployeeId}   /  From : {item.From}  /  To : {item.To}  /  Status : {item.Status}");
            }
            Console.ReadKey();
        }
    }
}
