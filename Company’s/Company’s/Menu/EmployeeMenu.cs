using Company_s.data;
using Company_s.Helpers;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Company_s.Menu
{
    public class EmployeeMenu
    {
        private readonly IEmployeeServices employeeServices;

        public EmployeeMenu(IEmployeeServices _employeeServices)
        {
            employeeServices = _employeeServices;
        }

        public  void Show()
        {
            employeeServices.EmployeeAdded += EmployeeServices_EmployeeAdded;


            while (true)
            {
                Console.WriteLine("Employee Menu :");
                Console.WriteLine("1.Add");
                Console.WriteLine("2.Edit");
                Console.WriteLine("3.Activate");
                Console.WriteLine("4.Deactivate");
                Console.WriteLine("5.Delete");
                Console.WriteLine("6.List Of Employee");
                Console.WriteLine("7.Search By Email");
                Console.WriteLine("8.Search By Name");
                Console.WriteLine("9.Change Dept");
                Console.WriteLine("10.Change Position");
                Console.WriteLine("11.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 11) break;
                switch (choice)
                {
                    case 1:Console.Clear(); AddEmployee(); break;
                    case 2: Console.Clear(); EditEmployee(); break;
                    case 3: Console.Clear(); ActivateEmployee(); break;
                    case 4: Console.Clear(); DeactivateEmployee(); break;
                    case 5: Console.Clear(); DeleteEmployee(); break;
                    case 6: Console.Clear(); GetALLEmployees(); break;
                    case 7: Console.Clear(); SearchEmployeeByEmail(); break;
                    case 8: Console.Clear(); SearchEmployeeByName(); break;
                    case 9: Console.Clear(); ChangeDept(); break;
                    case 10: Console.Clear(); ChangePos(); break;
                }
            }
        }

        private void AddEmployee()
        {
            var id = InputHelper.Prompt<int>("Enter Id");
            var fullName = InputHelper.Prompt<string>("Enter Full Name");
            var email = InputHelper.Prompt<string>("Enter Email");
            int deptId = 0;
            while (true)
            {
                Console.Write("Enter department id");
                if (int.TryParse(Console.ReadLine(), out deptId) || deptId == 0) break;
            }
            int posId = 0;

            while (true)
            {
                Console.Write("Enter postion id");
                if (int.TryParse(Console.ReadLine(), out posId) || posId == 0) break;
            }
           
            
            try
            {
                var employeedto = new DTO.EmployeeDTO
                {
                    Id = id,
                    FullName = fullName,
                    Email = email,
                    DepartmentId = deptId,
                    PositionId = posId,
                   
                };
                string result = employeeServices.Add(employeedto);
                if (result == "success")
                {
                    Console.WriteLine("Employee Added Successfully");
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            Console.ReadKey();
        }

        private void EmployeeServices_EmployeeAdded(object? sender, Employee e)
        {
            Console.WriteLine($"Employee Added: {e.FullName} - {e.Email}");
        }

        private void EditEmployee()
        {
            var id = InputHelper.Prompt<int>("Enter employee Id");
            var newName = InputHelper.Prompt<string>("Enter new name");
            try
            {
                employeeServices.Edit(id, newName);
                Console.WriteLine("Edit Name successfully");
                Console.ReadKey();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void ActivateEmployee()
        {
            var id = InputHelper.Prompt<int>("Enter employee Id");
            try
            {
                employeeServices.Activate(id);
                Console.WriteLine("Employee Activated Successfully");
                Console.ReadKey();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void DeactivateEmployee()
        {
            var id = InputHelper.Prompt<int>("Enter employee Id");
            try
            {
                employeeServices.Deactivate(id);
                Console.WriteLine("Employee InActivated Successfully");
                Console.ReadKey();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void DeleteEmployee()
        {
            var id = InputHelper.Prompt<int>("Enter employee Id");
            try
            {
                employeeServices.Delete(id);
                Console.WriteLine("Employee Deleted Successfully");
                Console.ReadKey();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        private void GetALLEmployees()
        {
            foreach (var item in employeeServices.GetAll())
            {
                Console.WriteLine($"Id : {item.Id}  /  Full Name : {item.FullName}   /  Department Id : {item.DepartmentId}  /  Postion Id : {item.PositionId}  /  Status : {item.Status}");
            }
            Console.ReadKey();
        }

        private void SearchEmployeeByEmail()
        {
            string email = InputHelper.Prompt<string>("Enter Email To Search Employee");
            Employee employee = null;
            try
            {
                 employee = employeeServices.SearchByEmail(email);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            if (employee != null)
            {
                Console.WriteLine($"Id : {employee.Id} / name : {employee.FullName} / Status : {employee.Status}");
            }
        }

        private void SearchEmployeeByName()
        {
            string Name = InputHelper.Prompt<string>("Enter Name To Search Employee");
            Employee employee = null;
            try
            {
                employee = employeeServices.SearchByName(Name);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            if (employee != null)
            {
                Console.WriteLine($"Id : {employee.Id} / name : {employee.FullName} / Status : {employee.Status}");
            }
        }

        private void ChangeDept()
        {
            var id = InputHelper.Prompt<int>("Enter id To Change DepartmentId");
            int departmentId = InputHelper.Prompt<int>("Enter DepartmentId To Change"); ;
            Employee empChangeDept = null;
            try
            {
                empChangeDept= employeeServices.ChangeDepartment(id, departmentId);

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            if (empChangeDept != null)
                Console.WriteLine($"Id : {empChangeDept.Id} / name : {empChangeDept.FullName} / Status : {empChangeDept.Status} / DepartmentId : {empChangeDept.DepartmentId}");
        }

        private void ChangePos()
        {
            int id = InputHelper.Prompt<int>("Enter id To Change Position Id");
            int postionId = InputHelper.Prompt<int>("Enter Position Id To Change");

            Employee empChangePos = null;
            try
            {
                empChangePos = employeeServices.ChangePostion(id, postionId);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            if (empChangePos != null)
                Console.WriteLine($"Id : {empChangePos.Id} / name : {empChangePos.FullName} / Status : {empChangePos.Status} / PostionId : {empChangePos.PositionId}");
        }

    }
}
