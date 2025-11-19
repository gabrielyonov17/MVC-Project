using MVC_Project.Model;
using MVC_Project.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.Controller
{
    public class PrimeOrNotPrimeController
    {
        private PrimeOrNotPrimeNumbers primeOrNotPrimeNumbers;
        private Display display;

        public PrimeOrNotPrimeController()
        {
            primeOrNotPrimeNumbers = new PrimeOrNotPrimeNumbers();
            display = new Display();

            display.Input();
            primeOrNotPrimeNumbers.Numbers = display.Numbers;

            primeOrNotPrimeNumbers.Calculate();
            display.P1 = primeOrNotPrimeNumbers.P1;
            display.P2 = primeOrNotPrimeNumbers.P2;

            display.Output();
        }
    }
}