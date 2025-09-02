using Company_s.data;
using Company_s.Helpers;
using Company_s.Menu;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace Company_s
{
    public class Program
    {
        static Context context = new Context();
        static IDepartmentServices departmentServices = new DepartmentServices(context);
        static IPositionServices positionServices = new PositionServices(context);
        static IEmployeeServices employeeServices = new EmployeeServices(context);
        static IShiftServices shiftServices = new ShiftServices(context);
        static IAttendanceRecordServices attendanceRecordServices = new AttendanceRecordServices(context);
        static ILeaveRequestServices requestServices = new LeaveRequestServices(context);
        static IReportService reportServices = new ReportService(context);
        static void Main(string[] args)
        {
            int choose;
          
            while (true) 
            {
                Menus.MainMenu();
                if (!int.TryParse(Console.ReadLine(), out choose)) { continue; }
                switch (choose)
                {
                    case 1: new EmployeeMenu(employeeServices).Show(); break;
                    case 2: new DepartmentMenu(departmentServices).Show(); break;
                    case 3: new PositionMenu(positionServices).Show(); break;
                    case 4: new ShiftMenu(shiftServices).Show(); break;
                    case 5: new AttendanceMenu(attendanceRecordServices).Show(); break;
                    case 6: new LeaveRequestMenu(requestServices).Show(); break;
                    case 7: new ReportMenu(reportServices).Show(); break;
                    case 8:Console.WriteLine("Exit "); Environment.Exit(0);break;
                }
            }

        }
    }
}