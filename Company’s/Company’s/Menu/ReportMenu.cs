using Company_s.Helpers;
using Company_s.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Menu
{
    public class ReportMenu
    {
        private readonly IReportService reportService;

        public ReportMenu(IReportService _reportService)
        {
            reportService = _reportService;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("Report Menu :");
                Console.WriteLine("1.HeadCount");
                Console.WriteLine("2.Upcoming approved leaves");
                Console.WriteLine("5.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 5) break;
                switch (choice)
                {
                    case 1:Console.Clear(); HeadCount(); break;
                    case 2:Console.Clear(); Upcoming(); break;
                }
            }
        }
        private void HeadCount()
        {
            foreach (var item in reportService.Headcount())
            {
                Console.WriteLine($"{item.Key} => {item.Value}");
            }
            Console.ReadKey();
        }

        private void Upcoming()
        {
            var NextDay = InputHelper.Prompt<int>("Enter Days Next");
            foreach (var leave in reportService.UpcomingApprovedLeaves(NextDay))
            {
                Console.WriteLine($"EmployeeId: {leave.EmployeeId}, From: {leave.From:yyyy-MM-dd}, To: {leave.To:yyyy-MM-dd}");
            }
            Console.ReadKey();
        }

    }
}
