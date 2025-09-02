using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.data
{
    /// <summary>
    /// Represents a Department in the company
    /// </summary>
    public class Department
    {
        private int id;
        /// <summary>
        /// Unique department ID. Must be non-negative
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
        private string name;
        /// <summary>
        /// Name of the department. Cannot be empty
        /// </summary>
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name cannot be empty");
                name = value;
            }
        }


    }
}
