using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Company_s.data
{
    /// <summary>
    /// Employee status
    /// </summary>
    public enum Status
    {
        Active,
        Inactive
    }
    /// <summary>
    /// Represents an employee in the company
    /// </summary>
    public class Employee
    {
        private int id;
        /// <summary>
        /// Unique employee ID. Must be non-negative
        /// </summary>
        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("Id must be non-negative");
                id = value;
            }
        }
        private string fullName;
        /// <summary>
        /// Full name of the employee. Cannot be empty
        /// </summary>
        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("FullName cannot be empty");
                fullName = value;
            }
        }
        private string email;
        /// <summary>
        /// Employee email. Must contain '@' and '.'
        /// </summary>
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
        /// <summary>
        /// Hire date of the employee. Cannot be in the future.
        /// </summary>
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
        /// <summary>
        /// Nullable department ID.
        /// </summary>
        public int? DepartmentId { get; set; }
        /// <summary>
        /// Nullable position ID.
        /// </summary>
        public int? PositionId { get; set; }
        private Status status { get; set; }
        /// <summary>
        /// Employee status (Active/Inactive).
        /// </summary>
        public Status Status
        {
            get { return status; }
            set
            {
                if (!Enum.IsDefined(typeof(Status), value))
                    throw new ArgumentException("Invalid employee status.");
                status = value;
            }
        }

        
    }
}
