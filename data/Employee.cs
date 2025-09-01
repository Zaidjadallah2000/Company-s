using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Company_s.data
{
    public enum Status
    {
        Active,
        Inactive
    }
    public class Employee
    {
        private int id;
        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("Id must be non-negative");
                id = value;
            }
        }
        public string FullName { get; set; }
        private string email;

        public string Email
        {
            get { return email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty");

                if (!value.Contains("@") || !value.Contains("."))
                    throw new ArgumentException("Invalid email format");

                email = value;
            }
        }
        private DateTime hireDate;

        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Hire date cannot be in the future.");
                hireDate = value;
            }
        }
        public int? DepartmentId { get; set; }
        public int? PositionId { get; set; }
        private Status status { get; set; }
        public Status Status
        {
            get { return status; }
            set
            {
                if (!Enum.IsDefined(typeof(Status), value))
                    throw new ArgumentException("Invalid employee status.");
            }
        }
    }
}
