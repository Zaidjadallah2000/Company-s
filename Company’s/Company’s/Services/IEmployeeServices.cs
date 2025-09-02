using Company_s.data;
using Company_s.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{
    public interface IEmployeeServices
    {
        event EventHandler<Employee> EmployeeAdded;
        string Add(EmployeeDTO employeedto);
        Employee Edit(int id, string name);
        bool Activate(int id);
        bool Deactivate(int id);
        bool Delete(int id);
        IReadOnlyList<Employee> GetAll();
        //Employee? FindById(int id);
        Employee SearchByName(string name);
        Employee SearchByEmail(string email);
        Employee ChangeDepartment(int id, int DepartmentId);
        Employee ChangePostion(int id, int PostionId);


    }
}
