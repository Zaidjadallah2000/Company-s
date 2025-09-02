using Company_s.data;
using Company_s.DTO;
using Company_s.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace Company_s.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly Context context;
        public EmployeeServices(Context _context)
        {
            context = _context;
        }
        public event EventHandler<Employee> EmployeeAdded;
        public bool Activate(int id)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if(emp.Status == Status.Active)
            {
                throw new ArgumentException($"Employee with id {id} is already active");
            }
            emp.Status = Status.Active;
            return true;
        }
        public string Add(EmployeeDTO employeedto)
        {
            var employee = new Employee
            {
                Id = employeedto.Id,
                FullName = employeedto.FullName,
                Email = employeedto.Email,
                DepartmentId = employeedto.DepartmentId,
                PositionId = employeedto.PositionId,
                HireDate = TimeHelper.GetCurrentTime(),
                Status = Status.Active
            };
            if (employee.DepartmentId != 0)
            {
                if (!context.Departments.Any(d => d.Id == employee.DepartmentId))
                    throw new ArgumentException("Department not Exist");
            }
            if (employee.PositionId != 0)
            {
                if (!context.Positions.Any(p => p.Id == employee.PositionId))
                    throw new ArgumentException("Position not Exist");
            }
            if (string.IsNullOrWhiteSpace(employee.Email) || !employee.Email.Contains("@"))
                throw new ArgumentException("Invalid email address");
            if(string.IsNullOrWhiteSpace(employee.FullName)) throw new ArgumentException("Full Name should not be empty");
            if (context.Employees.Any(e => e.Id == employee.Id || e.Email == employee.Email)) throw new InvalidOperationException("Employee already exists");
            context.Employees.Add(employee);
            EmployeeAdded?.Invoke(this, employee);
            return "success";
        }
        public Employee ChangeDepartment(int id , int DepartmentId)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if (!context.Departments.Any(d => d.Id == DepartmentId))
                throw new ArgumentException($"Department with id {DepartmentId} does not exist");
            emp.DepartmentId = DepartmentId;
            return emp;
        }
        public Employee ChangePostion(int id,int PostionId)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if (!context.Positions.Any(d => d.Id == PostionId))
                throw new ArgumentException($"Position with id {PostionId} does not exist.");
            emp.PositionId = PostionId;
            return emp;
        }
        public bool Deactivate(int id)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if (emp.Status == Status.Inactive)
            {
                throw new ArgumentException($"Employee with id {id} is already inactive");
            }
            emp.Status = Status.Inactive;
            return true;
        }
        public bool Delete(int id)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Id == id);
            
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if (context.LeaveRequests.Any(l => l.EmployeeId == emp.Id)) throw new ArgumentException($"Cannot delete employee with existing leave requests");
            if (context.AttendanceRecords.Any(a => a.EmployeeId == emp.Id)) throw new ArgumentException($"Cannot delete employee with existing Attendance Records");
            if (context.Shifts.Any(s => s.EmployeeId == emp.Id)) throw new ArgumentException($"Cannot delete employee with existing Shift");
            context.Employees.Remove(emp);
            return true;
        }
        public Employee Edit(int id,string name)
        {
           Employee emp = context.Employees.FirstOrDefault(e=>e.Id == id);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with id {id} does not exist");
            }
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Full Name should not be empty.");
            emp.FullName = name;
            return emp;
        }
        public IReadOnlyList<Employee> GetAll() => context.Employees;
        public Employee SearchByEmail(string email)
        {
            Employee emp = context.Employees.FirstOrDefault(e => e.Email == email);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with email: {email} does not exist");
            }
            return emp;
        }
        public Employee SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name must not be empty");
            Employee emp = context.Employees.FirstOrDefault(e => e.FullName == name);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with name '{name}' does not exist");
            }
            
            return emp;
        }
    }
}
