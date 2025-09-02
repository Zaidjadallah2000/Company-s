using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.data
{
    public class AttendanceRecord
    {
        private int id;
        public int Id
        {
            get { return id; }
            set {
                if(value < 0)throw new ArgumentOutOfRangeException("Id must be non-negative");
                id = value; 
            }
        }
        private int employeeId;
        public int EmployeeId
        {
            get { return employeeId; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException("Employee ID must be greater than zero");

                employeeId = value; }
        }
        private DateTime date;
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }
        private DateTime? checkIn;
        public DateTime? CheckIn
        {
            get { return checkIn; }
            set { checkIn = value; }
        }
        public DateTime? checkOut;
        public DateTime? CheckOut
        {
            get { return checkOut; }
            set { checkOut = value; }
        }

    }
}
