using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.data
{
    public enum StatusLeaves
    {
        Pending,
        Approved,
        Rejected
    }
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly From {  get; set; }
        public DateOnly To {  get; set; }
        public string Type { get; set; }
        public StatusLeaves Status { get; set; }
        public string? Reason { get; set; }
    }
}
