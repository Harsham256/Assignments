
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingments_Harsha
{
    internal class Assignment07
    {
        public static bool Prime(int n)
        {
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to prime number");
            bool choice = true;
            do
            {
                Console.WriteLine("enter the number to be checked");
                int n = int.Parse(Console.ReadLine());
                if (Prime(n))
                {
                    Console.WriteLine("prime number");
                }
                else
                {
                    Console.WriteLine("not a prime");
                }
                Console.WriteLine("to continue press y and n to discontinue");
                string n3 = (Console.ReadLine());
                choice = n3 == "y" ? true : false;

            }
            while (choice);
        }
    }
}