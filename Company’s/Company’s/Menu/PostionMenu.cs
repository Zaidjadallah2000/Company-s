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
    public class PositionMenu
    {
        private readonly IPositionServices positionServices;

        public PositionMenu(IPositionServices _positionServices)
        {
            positionServices = _positionServices;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("Position Menu :");
                Console.WriteLine("1.Add");
                Console.WriteLine("2.List Of Position");
                Console.WriteLine("3.Go To Main Menu");
                int choice = InputHelper.Prompt<int>("Choose option");
                if (choice == 3) break;
                switch (choice)
                {
                    case 1: Console.Clear(); AddPosition(); break;
                    case 2: Console.Clear(); GetALLPostion(); break;
                }
            }
        }

        private void AddPosition()
        {
            var Id = InputHelper.Prompt<int>("Enter Id");
            var Title = InputHelper.Prompt<string>("Enter Position Title");
            var MonthlySalary = InputHelper.Prompt<decimal>("Enter Monthly Salary");
            try
            {
                Position position = new Position()
            {
                Id = Id,
                Title = Title,
                MonthlySalary = MonthlySalary
            };
            
                string result = positionServices.Add(position);
                if (result == "success")
                {
                    Console.WriteLine("Postion Added Successfully");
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

        private void GetALLPostion()
        {
            foreach (var item in positionServices.GetAll())
            {
                Console.WriteLine($"Id : {item.Id}  /  Title : {item.Title}   /  Monthly Salary : {item.MonthlySalary}");
            }
            Console.ReadKey();
        }


    }
}
