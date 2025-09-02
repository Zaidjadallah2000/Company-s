using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Company_s.Helpers
{
    public class InputHelper
    {
        public static T Prompt<T>(string message)
        {
            while (true)
            {
                Console.Write(message + " : ");
                string input = Console.ReadLine();
                try
                {
                    T value = (T)Convert.ChangeType(input, typeof(T));
                    return value;
                }
                catch
                {
                    Console.WriteLine($"Invalid input Please enter a valid {typeof(T).Name}.");
                }
                
            }
        }

    }
}
