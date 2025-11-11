using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soru_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string input = "gh12cdy695m1";
            int maxNumber = 0;
            int currentNumber = 0;

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    currentNumber = currentNumber * 10 + (c - '0');
                }
                else
                {
                    maxNumber = Math.Max(maxNumber, currentNumber);
                    currentNumber = 0;
                }
            }

            maxNumber = Math.Max(maxNumber, currentNumber);
            Console.WriteLine("En büyük sayı: " + maxNumber);


        }
    }
}