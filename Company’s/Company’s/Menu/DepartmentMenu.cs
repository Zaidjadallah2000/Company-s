using Company_s.data;
using Company_s.Helpers;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Menu
{
    public class DepartmentMenu
    {
        private readonly IDepartmentServices departmentServices;

        public DepartmentMenu(IDepartmentServices _departmentServices)
        {
            departmentServices = _departmentServices;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("Department Menu :");
                Console.WriteLine("1.Add");
                Console.WriteLine("2.List Of Department");
                Console.WriteLine("3.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 3) break;
                switch (choice)
                {
                    case 1: Console.Clear(); AddDepartment(); break;
                    case 2: Console.Clear(); GetALLDepartment(); break;
                }
            }
        }
        private void AddDepartment()
        {
            var id = InputHelper.Prompt<int>("Enter Id");
            var Name = InputHelper.Prompt<string>("Enter Department Name");
            try
            {
                Department department = new Department()
            {
                Id = id,
                Name = Name
            };
            
                string result = departmentServices.Add(department);
                if (result == "success")
                {
                    Console.WriteLine("Department Added Successfully");
                }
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

        private void GetALLDepartment()
        {
            foreach (var item in departmentServices.GetAll())
            {
                Console.WriteLine($"Id : {item.Id}  /  Name : {item.Name}");
            }
            Console.ReadKey();
        }

    }
}
