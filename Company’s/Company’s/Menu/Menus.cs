using Company_s.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Menu
{
    internal class Menus
    {
        public static void MainMenu()
        {
            Console.WriteLine("Main menu: Please select a number :");
            Console.WriteLine("1.Employees (Add/Edit/Activate/Deactivate/Delete/List/Search/Change Dept/Position)");
            Console.WriteLine("2.Departments (Add/List)");
            Console.WriteLine("3.Positions (Add/List)");
            Console.WriteLine("4.Shifts (Assign/List by employee or date range)");
            Console.WriteLine("5.Attendance (Check-in/Check-out/List)");
            Console.WriteLine("6.Leaves (Submit/Approve/Reject/List)");
            Console.WriteLine("7.Reports (Headcount/Upcoming Leaves/Attendance Summary/Payroll Preview)");
            Console.WriteLine("8.Exit");
        }
      
    
        
       
     
        public static void ReportMenu()
        {
            Console.WriteLine("Report Menu :");
            Console.WriteLine("1.HeadCount");
            Console.WriteLine("2.Upcoming approved leaves");
            Console.WriteLine("5.Go To Main Menu");
        }


    }
}
