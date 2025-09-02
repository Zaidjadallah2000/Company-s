using Company_s.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{

    public class DepartmentServices : IDepartmentServices
    {
        public DepartmentServices(Context _context)
        {
            context = _context;
        }
        private readonly Context context;

        public string Add(Department department)
        {
            if (department.Name == null) throw new ArgumentException("Department name cannot be empty");
            if (context.Departments.Any(d=>d.Id == department.Id || d.Name == department.Name)) throw new InvalidOperationException("Department already exists");
            context.Departments.Add(department);
            return "success";
        }
        public IReadOnlyList<Department> GetAll()
        {
            IReadOnlyList<Department> depts = context.Departments;
            return depts;
        }
    }
}
