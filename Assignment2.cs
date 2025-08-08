using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Write a function that takes an array of numbers and it should display the Odd and Even numbers

namespace SampleConApp
{
    internal class Assignment2
    {
        public static void Main(string[] args)
        {
            ArrayList numbers = new ArrayList(); 

            Console.WriteLine("How many numbers you want to enter?");
            int count = Convert.ToInt32(Console.ReadLine());
            if (count <= 0)
            {
                Console.WriteLine("Please enter a valid count greater than 0.");
                return;
            }
            Console.WriteLine("Enter the numbers one by one:");
            for (int i = 0; i < count; i++)
            {
                int num = Convert.ToInt32(Console.ReadLine());
                numbers.Add(num);
            }
            Console.WriteLine("The Odd numbers are:");
            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                {
                    Console.WriteLine(number);
                }
            }
            Console.WriteLine("The Even numbers are:");
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine(number);
                }
            }
            Console.WriteLine("Press any key to exit...");
        }
    }
}