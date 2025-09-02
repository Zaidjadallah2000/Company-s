using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.data
{
    /// <summary>
    /// Represents a Position in the company
    /// </summary>
    public class Position
    {
        private int id;
        /// <summary>
        /// Unique position ID. Must be non-negative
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
        /// <summary>
        /// Title of the position. Cannot be empty
        /// </summary>
        private string title;
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Title cannot be empty");
                title = value;
            }
        }
        private decimal monthlySalary;
        public decimal MonthlySalary
        {
            get { return monthlySalary; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("MonthlySalary must be non-negative");
                monthlySalary = value;
            }
        }
    }
}
