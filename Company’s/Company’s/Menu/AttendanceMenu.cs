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
    public class AttendanceMenu
    {
        private readonly IAttendanceRecordServices attendanceRecordServices;

        public AttendanceMenu(IAttendanceRecordServices _attendanceRecordServices)
        {
            attendanceRecordServices = _attendanceRecordServices;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("Attendance Menu :");
                Console.WriteLine("1.Check In");
                Console.WriteLine("2.Check Out");
                Console.WriteLine("3.List Of Attendance");
                Console.WriteLine("4.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 4) break;
                switch (choice)
                {
                    case 1: Console.Clear(); CheckIn(); break;
                    case 2: Console.Clear(); CheckOut(); break;
                    case 3: Console.Clear(); GetALLAttendance(); break;
                }
            }
        }
        private void CheckIn()
        {
            var employeeId = InputHelper.Prompt<int>("Enter Employee Id To Check In");
            try
            {
                 attendanceRecordServices.CheckIn(employeeId);
                Console.WriteLine("CheckIn Successfully");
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

        private void CheckOut()
        {
            var employeeId = InputHelper.Prompt<int>("Enter Employee Id To Check In");

            try
            {
                attendanceRecordServices.CheckOut(employeeId);
                Console.WriteLine("CheckOut Successfully");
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

        private void GetALLAttendance()
        {
            var employeeId = InputHelper.Prompt<int>("Enter Employee Id ");
            var startDate = InputHelper.Prompt<DateTime>("Enter Start Date ");
            var endDate = InputHelper.Prompt<DateTime>("Enter End Date ");
            try
            {
                if (attendanceRecordServices.GetAll(employeeId, startDate, endDate).Count <= 0)
                {
                    Console.WriteLine("List Is Empty");
                }
                foreach (var item in attendanceRecordServices.GetAll(employeeId, startDate, endDate))
                {


                    var checkout = item.CheckOut.ToString();
                    if (item.CheckOut == null)
                    {
                        checkout = "missing check-out";
                    }
                    Console.WriteLine($"Id : {item.Id}  /  Check In : {item.CheckIn}  /  Check Out : {checkout}");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}
