using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.View
{
    public class Display
    {
        public List<int> Numbers { get; private set; }
        public double P1 { get; set; }
        public double P2 { get; set; }

        public void Input()
        {
            Console.Write("Enter numbers: ");
            Numbers = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        }

        public void Output()
        {
            Console.WriteLine($"Prime numbers: {P1:F2}%");
            Console.WriteLine($"Not prime numbers: {P2:F2}%");
        }
    }
}