using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.Model
{
    public class PrimeOrNotPrimeNumbers
    {
        public List<int> Numbers { get; set; }
        public double P1 { get; private set; }
        public double P2 { get; private set; }

        public void Calculate()
        {
            int countPrime = 0;
            int countNotPrime = 0;

            int total = Numbers.Count;

            foreach (var n in Numbers)
            {
                if (IsPrime(n))
                {
                    countPrime++;
                }
                else
                {
                    countNotPrime++;
                }
            }

            if (total == 0)
            {
                P1 = 0;
            }
            else
            {
                P1 = (double)countPrime * 100 / total;
            }

            if (total == 0)
            {
                P2 = 0;
            }
            else
            {
                P2 = (double)countNotPrime * 100 / total;
            }
        }

        private bool IsPrime(int number)
        {
            if (number <= 1)
            {
                return false;
            }

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}