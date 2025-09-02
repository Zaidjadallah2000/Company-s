using Company_s.data;
using Company_s.Helpers;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Company_s.Menu
{
    internal class ShiftMenu
    {
        private readonly IShiftServices shiftServices;

        public ShiftMenu(IShiftServices _shiftServices)
        {
            shiftServices = _shiftServices;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("Shift Menu :");
                Console.WriteLine("1.Assign Shift");
                Console.WriteLine("2.List Of Shift");
                Console.WriteLine("3.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 3) break;
                switch (choice)
                {
                    case 1: Console.Clear(); AddShift(); break;
                    case 2: Console.Clear(); GetALLShifts(); break;
                }
            }
        }
        private void AddShift()
        {
            var id = InputHelper.Prompt<int>("Enter Id ");
            var employeeId = InputHelper.Prompt<int>("Enter Employee Id ");
            var date = InputHelper.Prompt<DateTime>("Enter Date ");
            var startTime = InputHelper.Prompt<DateTime>("Enter Start Time ");
            var endTime = InputHelper.Prompt<DateTime>("Enter End Time ");

            Shift shift = new Shift()
            {
                Id = id,
                EmployeeId = employeeId,
                Date = date,
                StartTime = startTime,
                EndTime = endTime
            };
            try
            {
                string result = shiftServices.Assign(shift);
                if (result == "success")
                {
                    Console.WriteLine("Shift Added Successfully");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }
        private void GetALLShifts()
        {
            foreach (var item in shiftServices.GetAll())
            {
                Console.WriteLine($"Id : {item.Id}  /  EmployeeId : {item.EmployeeId}   /  Date : {item.Date}  /  Start Time : {item.StartTime}  /  End Time : {item.EndTime}");
            }
            Console.ReadKey();
        }
    }
}
